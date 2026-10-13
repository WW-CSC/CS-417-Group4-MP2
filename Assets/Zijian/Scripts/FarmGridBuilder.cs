using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Zijian
{
    public sealed class FarmGridBuilder : MonoBehaviour
    {
        [SerializeField] FarmBuildPiece[] catalog;
        [SerializeField] Collider buildGround;
        [SerializeField] NearFarInteractor[] controllers;
        [SerializeField] Transform menuAnchor;
        [SerializeField] Material validMaterial, invalidMaterial;
        [SerializeField] float cellSize = 2;
        [SerializeField] int columns = 5, rows = 5;
        [SerializeField] FarmResources resources;
        [SerializeField, Min(.1f)] float neighborInterval = 2;
        float nextNeighborTransfer;
        static readonly Vector2Int[] Neighbors = { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };
        readonly Dictionary<Vector2Int, Occupancy> cells = new();
        readonly List<FarmBuildPiece> placed = new();
        Transform marker;
        Renderer[] markerEdges;
        Text selection, feedback;
        Button[] options;
        Canvas menu;
        int selected = -1;
        public int SelectedIndex => selected;
        public int PlacedCount => placed.Count;
        public FarmBuildPiece[] Catalog => catalog;
        public bool BindControllers(NearFarInteractor left, NearFarInteractor right)
        {
            if (left == null || right == null || left == right) return false;
            controllers = new[] { left, right };
            return true;
        }
        public string LastMessage { get; private set; } = "Choose a building, then point at the yard and press trigger.";
        sealed class Occupancy { public FarmBuildPiece foundation, building; }

        void Awake()
        {
            if (catalog == null || catalog.Length != 8 || buildGround == null || menuAnchor == null || controllers == null || controllers.Length != 2 || resources == null)
            { Debug.LogError("Building yard needs eight prefabs, inventory, ground, menu anchor and two controller references.", this); enabled = false; return; }
            foreach (var piece in catalog)
                if (piece == null) { Debug.LogError("Missing building prefab in catalog.", this); enabled = false; return; }
            CreateMarker();
            CreateMenu();
        }

        void OnEnable() { if (menu != null) menu.gameObject.SetActive(true); }
        void OnDisable() { if (marker != null) marker.gameObject.SetActive(false); if (menu != null) menu.gameObject.SetActive(false); }

        void Update()
        {
            if (Time.time >= nextNeighborTransfer)
            {
                nextNeighborTransfer = Time.time + neighborInterval;
                TransferNeighbors();
            }
            if (selected < 0) { marker.gameObject.SetActive(false); return; }
            bool previewShown = false;
            foreach (var controller in controllers)
            {
                if (controller == null || !controller.isActiveAndEnabled || controller.TryGetCurrentUIRaycastResult(out _)) continue;
                var origin = controller.curveOrigin;
                if (origin == null || !Physics.Raycast(origin.position, origin.forward, out var hit, 20, ~0, QueryTriggerInteraction.Ignore)) continue;
                var piece = hit.collider.GetComponentInParent<FarmBuildPiece>();
                if (hit.collider != buildGround && (piece == null || !placed.Contains(piece))) continue;
                var cell = WorldToCell(hit.point);
                string reason;
                bool valid = CanPlace(selected, cell, out reason);
                if (!previewShown)
                {
                    previewShown = true;
                    marker.gameObject.SetActive(true);
                    marker.position = CellToWorld(cell) + Vector3.up * .14f;
                    foreach (var edge in markerEdges) edge.sharedMaterial = valid ? validMaterial : invalidMaterial;
                    selection.text = FarmBuildPiece.DisplayName(catalog[selected].Kind) + "  |  " + (valid ? "Ready — press trigger" : reason);
                }
                if (controller.uiPressInput.ReadWasPerformedThisFrame())
                {
                    TryPlace(selected, hit.point, out reason);
                    feedback.text = LastMessage;
                    // One press produces at most one object, even if both hands press together.
                    break;
                }
            }
            if (!previewShown) { marker.gameObject.SetActive(false); selection.text = FarmBuildPiece.DisplayName(catalog[selected].Kind) + "  |  Point at the building yard"; }
        }

        public Vector2Int WorldToCell(Vector3 point)
        {
            var local = transform.InverseTransformPoint(point);
            return new Vector2Int(Mathf.FloorToInt(local.x / cellSize + .5f), Mathf.FloorToInt(local.z / cellSize + .5f));
        }
        public Vector3 CellToWorld(Vector2Int cell) => transform.TransformPoint(new Vector3(cell.x * cellSize, 0, cell.y * cellSize));

        public bool CanPlace(int index, Vector2Int cell, out string reason)
        {
            if (index < 0 || index >= catalog.Length) { reason = "Choose a building first"; return false; }
            if (cell.x < 0 || cell.y < 0 || cell.x >= columns || cell.y >= rows) { reason = "Outside the building yard"; return false; }
            var prefab = catalog[index];
            cells.TryGetValue(cell, out var occupancy);
            if (occupancy != null && occupancy.building != null) { reason = "Cell already has a building"; return false; }
            if (prefab.IsFoundation)
            {
                if (occupancy != null && occupancy.foundation != null) { reason = "Cell already has a foundation"; return false; }
            }
            else if (prefab.RequiredFoundation >= 0)
            {
                if (occupancy == null || occupancy.foundation == null || (int)occupancy.foundation.Kind != prefab.RequiredFoundation)
                { reason = "Requires " + FarmBuildPiece.DisplayName((FarmBuildKind)prefab.RequiredFoundation); return false; }
            }
            else if (occupancy != null && occupancy.foundation != null)
            { reason = "Housing pads are reserved for their matching housing"; return false; }
            reason = "Ready";
            return true;
        }

        public bool TryPlace(int index, Vector3 point, out string message)
        {
            var cell = WorldToCell(point);
            if (!CanPlace(index, cell, out message)) { LastMessage = message; return false; }
            if (!cells.TryGetValue(cell, out var occupancy)) { occupancy = new Occupancy(); cells.Add(cell, occupancy); }
            var instance = Instantiate(catalog[index], transform);
            instance.name = FarmBuildPiece.DisplayName(instance.Kind) + " [" + cell.x + "," + cell.y + "]";
            instance.transform.position = CellToWorld(cell) + transform.up * (!instance.IsFoundation && occupancy.foundation != null ? .12f : 0);
            instance.transform.rotation = transform.rotation;
            instance.SetCell(cell);
            if (instance.IsFoundation) occupancy.foundation = instance; else occupancy.building = instance;
            placed.Add(instance);
            var stock = instance.GetComponent<FarmBuildingStock>();
            if (stock != null) stock.Initialize(resources, this);
            message = "Built " + FarmBuildPiece.DisplayName(instance.Kind) + " at " + cell.x + ", " + cell.y + ".";
            LastMessage = message;
            return true;
        }

        public FarmBuildPiece FoundationAt(Vector2Int cell) => cells.TryGetValue(cell, out var value) ? value.foundation : null;
        public FarmBuildPiece BuildingAt(Vector2Int cell) => cells.TryGetValue(cell, out var value) ? value.building : null;

        public void TransferNeighbors()
        {
            foreach (var entry in cells)
            {
                var source = entry.Value.building;
                if (source == null || (source.Kind != FarmBuildKind.FeedTrough && source.Kind != FarmBuildKind.WaterTrough)) continue;
                var supplier = source.GetComponent<FarmBuildingStock>();
                if (supplier == null) continue;
                foreach (var offset in Neighbors)
                {
                    var target = BuildingAt(entry.Key + offset);
                    if (target != null) supplier.TransferOneTo(target.GetComponent<FarmBuildingStock>());
                }
            }
        }

        public void Select(int index)
        {
            if (index < -1 || index >= catalog.Length) return;
            selected = index;
            LastMessage = index < 0 ? "Building mode stopped." : "Selected " + FarmBuildPiece.DisplayName(catalog[index].Kind) + ". Placement is free.";
            if (feedback != null) feedback.text = LastMessage;
            if (selection != null) selection.text = index < 0 ? "Choose one of the eight buildings below" : LastMessage;
            if (options != null) for (int i = 0; i < options.Length; i++) options[i].image.color = i == index ? new Color(.75f,.55f,.18f) : new Color(.25f,.43f,.30f);
        }

        public bool UndoLast()
        {
            if (placed.Count == 0) { LastMessage = "Nothing to undo."; if (feedback != null) feedback.text = LastMessage; return false; }
            var piece = placed[placed.Count - 1]; placed.RemoveAt(placed.Count - 1);
            var occupancy = cells[piece.Cell];
            if (piece.IsFoundation) occupancy.foundation = null; else occupancy.building = null;
            if (occupancy.foundation == null && occupancy.building == null) cells.Remove(piece.Cell);
            Destroy(piece.gameObject);
            LastMessage = "Last placement removed."; feedback.text = LastMessage;
            return true;
        }

        void CreateMarker()
        {
            marker = new GameObject("PlacementPreview").transform; marker.SetParent(transform, false);
            markerEdges = new Renderer[4];
            for (int i = 0; i < 4; i++)
            {
                var edge = GameObject.CreatePrimitive(PrimitiveType.Cube); edge.name = "PreviewEdge"; edge.transform.SetParent(marker, false);
                Destroy(edge.GetComponent<Collider>());
                bool horizontal = i < 2;
                edge.transform.localPosition = horizontal ? new Vector3(0,0,(i == 0 ? -1 : 1)*.88f) : new Vector3((i == 2 ? -1 : 1)*.88f,0,0);
                edge.transform.localScale = horizontal ? new Vector3(1.8f,.035f,.035f) : new Vector3(.035f,.035f,1.8f);
                markerEdges[i] = edge.GetComponent<Renderer>();
            }
            marker.gameObject.SetActive(false);
        }

        void CreateMenu()
        {
            var go = new GameObject("BuildingMenu", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster));
            go.transform.SetParent(menuAnchor, false);
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(760, 670); go.transform.localScale = Vector3.one * .003f;
            menu = go.GetComponent<Canvas>(); menu.renderMode = RenderMode.WorldSpace; menu.worldCamera = Camera.main;
            go.GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceGraphicRaycaster>().checkFor3DOcclusion = true;
            go.GetComponent<GraphicRaycaster>().blockingObjects = GraphicRaycaster.BlockingObjects.ThreeD;
            go.AddComponent<Image>().color = new Color(.96f,.95f,.89f);
            Label(go.transform,"Title","BUILDING YARD  /  FREE PLACEMENT",30,new Vector2(20,610),new Vector2(740,655));
            Label(go.transform,"Instructions","Select a building. Point at a yard cell and press that controller's trigger. Housing needs its matching pad.",24,new Vector2(20,530),new Vector2(740,605));
            selection = Label(go.transform,"Selection","Choose one of the eight buildings below",22,new Vector2(20,465),new Vector2(740,527));
            options = new Button[8];
            for (int i = 0; i < 8; i++)
            {
                int choice = i; int column = i % 2, row = i / 2;
                options[i] = Button(go.transform,"BuildOption_"+i,FarmBuildPiece.DisplayName(catalog[i].Kind),new Vector2(20+column*365,370-row*80),new Vector2(375+column*365,440-row*80),()=>Select(choice));
            }
            feedback = Label(go.transform,"Feedback",LastMessage,22,new Vector2(20,63),new Vector2(740,123));
            Button(go.transform,"UndoButton","Undo last",new Vector2(20,12),new Vector2(375,60),()=>UndoLast());
            Button(go.transform,"StopButton","Stop building",new Vector2(385,12),new Vector2(740,60),()=>Select(-1));
        }
        RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform)); var rect = go.GetComponent<RectTransform>(); rect.SetParent(parent,false);
            rect.anchorMin = rect.anchorMax = Vector2.zero; rect.offsetMin = min; rect.offsetMax = max; return rect;
        }
        Text Label(Transform parent,string name,string value,int size,Vector2 min,Vector2 max)
        {
            var text = Rect(name,parent,min,max).gameObject.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.text = value; text.fontSize = size; text.color = new Color(.14f,.21f,.20f); text.raycastTarget = false; text.alignment = TextAnchor.MiddleLeft; return text;
        }
        Button Button(Transform parent,string name,string caption,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
        {
            var rect = Rect(name,parent,min,max); var image = rect.gameObject.AddComponent<Image>(); image.color = new Color(.25f,.43f,.30f);
            var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            var text = Label(rect,name+"Caption",caption,24,Vector2.zero,max-min); text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
            return button;
        }
    }
}
