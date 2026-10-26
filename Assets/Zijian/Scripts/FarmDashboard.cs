using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace Zijian
{
    public sealed class FarmDashboard : MonoBehaviour
    {
        [SerializeField] FarmResources resources;
        [SerializeField] AnimalPenSpawner[] pens;
        [SerializeField] XRSimpleInteractable feedStation;
        [SerializeField] XRSimpleInteractable waterStation;
        Font font;
        Card[] cards;
        Card feedSupplies, waterSupplies;
        Card[] allCards;
        float nextRefresh;
        static readonly Color Ink = new Color(.14f, .21f, .20f);
        static readonly Color Cream = new Color(.96f, .95f, .89f);
        static readonly Color Green = new Color(.25f, .43f, .30f);
        static readonly Color Gold = new Color(.79f, .56f, .20f);

        sealed class Card
        {
            public Text nutrition, hydration, production, health, status, feedback;
            public Image nutritionBar, hydrationBar, productionBar, healthBar;
            public Button feed, water, collect;
            public Text inventory;
            public Canvas canvas;
            public FarmPanelHover hover;
            public XRSimpleInteractable target;
            public FarmAnimalStatusDisplay overhead;
            public bool opened, actionsArmed;
            public XRInputButtonReader openingTrigger;
            public int releasedFrame = -1;
            public CanvasGroup inputGate;
            public Canvas hint;
            public bool hintCompleted;
            public float panelHeight = 1.85f;
            public bool aboveTarget;
            public Collider boundsCollider;
        }

        void Awake()
        {
            if (resources == null || pens == null || pens.Length != 3)
            {
                Debug.LogError("Animal dashboard requires player resources and three pens.", this);
                enabled = false;
                return;
            }
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Build();
        }

        void OnEnable()
        {
            if (cards == null) return;
            foreach (var card in cards)
                if (card.overhead != null) card.overhead.enabled = true;
        }

        void OnDisable()
        {
            if (cards == null) return;
            foreach (var card in allCards)
            {
                CloseCard(card);
                card.hint.gameObject.SetActive(false);
                if (card.overhead != null) card.overhead.enabled = false;
            }
        }

        void Update()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                var card = cards[i];
                if (card.target == null && pens[i].Current != null)
                {
                    card.target = pens[i].Current.GetComponent<XRSimpleInteractable>();
                    card.boundsCollider = card.target.GetComponent<Collider>();
                    card.overhead = pens[i].Current.GetComponent<FarmAnimalStatusDisplay>();
                    if (card.overhead == null)
                        card.overhead = pens[i].Current.gameObject.AddComponent<FarmAnimalStatusDisplay>();
                    card.overhead.Initialize(pens[i].Current, card.canvas);
                }
            }
            foreach (var card in allCards) UpdatePanel(card);
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + .1f;
            Refresh();
        }

        void UpdatePanel(Card card)
        {
            if (!card.opened && card.target != null)
            {
                // Use the pointing interactor's UI trigger, not Select (the rig binds Select to grip).
                foreach (var interactor in card.target.interactorsHovering)
                {
                    XRInputButtonReader trigger = null;
                    bool overUI = false;
                    if (interactor is NearFarInteractor nearFar)
                    {
                        trigger = nearFar.uiPressInput;
                        overUI = nearFar.TryGetCurrentUIRaycastResult(out _);
                    }
                    else if (interactor is XRRayInteractor ray)
                    {
                        trigger = ray.uiPressInput;
                        overUI = ray.TryGetCurrentUIRaycastResult(out _);
                    }
                    if (overUI || trigger == null || !trigger.ReadWasPerformedThisFrame()) continue;
                    foreach (var other in allCards) CloseCard(other);
                    card.opened = true;
                    card.hintCompleted = true;
                    card.hint.gameObject.SetActive(false);
                    card.openingTrigger = trigger;
                    card.releasedFrame = -1;
                    card.inputGate.interactable = false;
                    PositionCard(card, card.panelHeight, card.aboveTarget);
                    card.canvas.gameObject.SetActive(true);
                    break;
                }
            }
            UpdateHint(card);
            if (!card.opened || card.actionsArmed) return;
            // The press that opens the panel must not also feed, water, collect or close it.
            // Arm one frame after release so the UI module has consumed that release first.
            if (card.openingTrigger.ReadIsPerformed()) card.releasedFrame = -1;
            else if (card.releasedFrame < 0) card.releasedFrame = Time.frameCount;
            else if (Time.frameCount > card.releasedFrame)
            {
                card.actionsArmed = true;
                card.inputGate.interactable = true;
            }
        }

        static void CloseCard(Card card)
        {
            card.opened = false;
            card.actionsArmed = false;
            card.openingTrigger = null;
            card.releasedFrame = -1;
            card.canvas.gameObject.SetActive(false);
        }

        void UpdateHint(Card card)
        {
            bool visible = !card.hintCompleted && !card.opened && card.target != null && card.target.isHovered;
            card.hint.gameObject.SetActive(visible);
            if (!visible || Camera.main == null) return;
            var bounds = card.boundsCollider.bounds;
            card.hint.transform.position = new Vector3(bounds.center.x, bounds.max.y + .70f, bounds.center.z);
            var towardViewer = Camera.main.transform.position - card.hint.transform.position;
            if (towardViewer.sqrMagnitude > .01f)
                card.hint.transform.rotation = Quaternion.LookRotation(-towardViewer);
        }

        void PositionCard(Card card, float height, bool aboveTarget = false)
        {
            var camera = Camera.main;
            if (camera == null) return;
            card.canvas.worldCamera = camera;
            // Face the viewer once on opening; keep buttons still while aiming.
            var bounds = card.boundsCollider.bounds;
            Vector3 towardViewer = camera.transform.position - bounds.center;
            towardViewer.y = 0;
            if (towardViewer.sqrMagnitude <= .01f) return;
            towardViewer.Normalize();
            // Place the UI outside the animal's collider so its own
            // body cannot block the controller-to-button raycast.
            float clearance = aboveTarget ? 0 : Mathf.Abs(towardViewer.x) * bounds.extents.x
                + Mathf.Abs(towardViewer.z) * bounds.extents.z + .35f;
            Vector3 position = bounds.center + towardViewer * clearance;
            position.y = card.canvas.transform.parent.position.y + height;
            card.canvas.transform.position = position;
            card.canvas.transform.rotation = Quaternion.LookRotation(-towardViewer);
        }

        RectTransform Rect(string name, Transform parent, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = go.GetComponent<RectTransform>(); rect.SetParent(parent, false);
            rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = offsetMin; rect.offsetMax = offsetMax;
            return rect;
        }

        Image Panel(string name, Transform parent, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var rect = Rect(name,parent,min,max,offsetMin,offsetMax);
            var image = rect.gameObject.AddComponent<Image>(); image.color = color; return image;
        }

        Text Label(string name, Transform parent, string text, int size, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var rect = Rect(name,parent,min,max,offsetMin,offsetMax);
            var label = rect.gameObject.AddComponent<Text>(); label.font = font; label.text = text; label.fontSize = size;
            label.color = color; label.alignment = align; label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap; label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }

        void Build()
        {
            cards = new Card[3];
            for (int i = 0; i < cards.Length; i++)
            {
                int index = i;
                var card = cards[i] = CreateCard("AnimalPanel_" + i, pens[i].transform, new Vector2(600, 440));
                var ui = card.canvas.gameObject;
                var box = Panel("Card", ui.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Cream);
                string name=pens[i].AnimalPrefab.Kind.ToString().ToUpperInvariant();
                CreateHint(card, name + " CARE", "Feed, water & collect " + pens[i].AnimalPrefab.Product.ToString().ToLowerInvariant() + ".");
                Label("AnimalName",box.transform,name + "  /  CARE",28,new Vector2(0,1),Vector2.one,new Vector2(18,-40),new Vector2(-18,-5),Ink);
                card.status=Label("Status",box.transform,"Growing",17,new Vector2(.50f,1),Vector2.one,new Vector2(0,-40),new Vector2(-18,-5),Green,TextAnchor.MiddleRight);
                Bar(box.transform,"Nutrition",50,Green,out card.nutrition,out card.nutritionBar);
                Bar(box.transform,"Hydration",93,new Color(.27f,.53f,.64f),out card.hydration,out card.hydrationBar);
                Bar(box.transform,"Production",136,Gold,out card.production,out card.productionBar);
                Bar(box.transform,"Health",179,Green,out card.health,out card.healthBar);
                card.feedback=Label("Feedback",box.transform,"",19,new Vector2(0,0),new Vector2(1,0),new Vector2(18,53),new Vector2(-18,76),Ink);
                card.feed=ActionButton(box.transform,"Feed",0,()=>Act(index,0),4);
                card.water=ActionButton(box.transform,"Water",1,()=>Act(index,1),4);
                card.collect=ActionButton(box.transform,"Collect",2,()=>Act(index,2),4);
                ActionButton(box.transform,"Close",3,()=>CloseCard(card),4);
                card.inventory = Label("Resources", box.transform, "", 20, new Vector2(0, 0), new Vector2(1, 0), new Vector2(18, 83), new Vector2(-18, 162), Ink);
                ui.SetActive(false);
            }
            feedSupplies = CreateSupplyCard(feedStation, FarmResource.Feed);
            waterSupplies = CreateSupplyCard(waterStation, FarmResource.Water);
            var list = new System.Collections.Generic.List<Card>(cards);
            if (feedSupplies != null) list.Add(feedSupplies);
            if (waterSupplies != null) list.Add(waterSupplies);
            allCards = list.ToArray();
            Refresh();
        }

        void CreateHint(Card card, string title, string detail)
        {
            // No raycaster: the tutorial must not intercept the animal/station trigger.
            var go = new GameObject(card.canvas.name + "_TriggerHint", typeof(RectTransform), typeof(Canvas));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(card.canvas.transform.parent, false);
            rect.sizeDelta = new Vector2(card.aboveTarget ? 400 : 520, 146);
            rect.localScale = Vector3.one * (card.aboveTarget ? .002f : .0025f);
            card.hint = go.GetComponent<Canvas>();
            card.hint.renderMode = RenderMode.WorldSpace;
            var background = Panel("HintBackground", go.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Cream);
            background.raycastTarget = false;
            Label("HintText", background.transform, title + "\nPress trigger to open\n" + detail, 25, Vector2.zero, Vector2.one, new Vector2(10, 8), new Vector2(-10, -8), Ink, TextAnchor.MiddleCenter);
            go.SetActive(false);
        }

        Card CreateSupplyCard(XRSimpleInteractable target, FarmResource resource)
        {
            if (target == null) return null;
            var card = CreateCard(resource + "RefillPanel", target.transform, new Vector2(600, 245));
            card.canvas.transform.localScale = Vector3.one * .002f;
            card.target = target;
            card.boundsCollider = target.GetComponent<Collider>();
            card.panelHeight = 1.7f;
            card.aboveTarget = true;
            CreateHint(card, resource.ToString().ToUpperInvariant() + " REFILL", "Refill " + resource.ToString().ToLowerInvariant() + " to " + FarmResources.SupplyCapacity + " for free.");
            var box = Panel("Card", card.canvas.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Cream);
            Label("Title", box.transform, resource.ToString().ToUpperInvariant() + "  /  FREE REFILL", 28, new Vector2(0, 1), Vector2.one, new Vector2(18, -45), new Vector2(-18, -5), Ink);
            Label("Instructions", box.transform, "Refill up to " + FarmResources.SupplyCapacity + ". Return whenever you run low.", 21, new Vector2(0, 1), Vector2.one, new Vector2(18, -100), new Vector2(-18, -47), Ink);
            card.inventory = Label("Resources", box.transform, "", 23, Vector2.zero, Vector2.one, new Vector2(18, 88), new Vector2(-18, -106), Ink);
            card.feedback = Label("Feedback", box.transform, "", 19, Vector2.zero, new Vector2(1, 0), new Vector2(18, 54), new Vector2(-18, 83), Ink);
            card.feed = ActionButton(box.transform, "Refill " + resource, 0, () => Refill(card, resource), 2);
            ActionButton(box.transform, "Close", 1, () => CloseCard(card), 2);
            card.canvas.gameObject.SetActive(false);
            return card;
        }

        Card CreateCard(string name, Transform parent, Vector2 size)
        {
            var ui = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(TrackedDeviceGraphicRaycaster), typeof(GraphicRaycaster), typeof(FarmPanelHover));
            var rect = ui.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.localScale = Vector3.one * .0025f;
            var card = new Card { canvas = ui.GetComponent<Canvas>(), hover = ui.GetComponent<FarmPanelHover>() };
            card.canvas.renderMode = RenderMode.WorldSpace;
            card.inputGate = ui.AddComponent<CanvasGroup>();
            card.canvas.worldCamera = Camera.main;
            ui.GetComponent<TrackedDeviceGraphicRaycaster>().checkFor3DOcclusion = true;
            // MP1's Point and Click uses a screen ray to recognize UI, then sends
            // a trigger press through the tracked controller path.
            ui.GetComponent<GraphicRaycaster>().blockingObjects = GraphicRaycaster.BlockingObjects.ThreeD;
            return card;
        }

        void Refill(Card card, FarmResource resource)
        {
            if (!resources.RefillSupply(resource)) return;
            card.feedback.text = resource + " refilled. Ready to care for the animals.";
            Refresh();
        }

        void Bar(Transform parent,string name,float top,Color color,out Text text,out Image fill)
        {
            text=Label(name+"Value",parent,name,21,new Vector2(0,1),Vector2.one,new Vector2(18,-top-23),new Vector2(-18,-top),Ink);
            var background=Panel(name+"Track",parent,new Vector2(0,1),Vector2.one,new Vector2(18,-top-34),new Vector2(-18,-top-26),new Color(.82f,.84f,.78f));
            fill=Panel(name+"Fill",background.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,color);
            fill.raycastTarget=false;
        }

        Button ActionButton(Transform parent,string name,int index,UnityEngine.Events.UnityAction action,int columns=3)
        {
            var panel=Panel(name+"Button",parent,new Vector2(index/(float)columns,0),new Vector2((index+1)/(float)columns,0),new Vector2(index==0?18:5,12),new Vector2(index==columns-1?-18:-5,50),Green);
            var button=panel.gameObject.AddComponent<Button>(); button.targetGraphic=panel;
            var colors=button.colors; colors.normalColor=Color.white; colors.highlightedColor=new Color(1.15f,1.15f,1.15f); colors.pressedColor=new Color(.75f,.85f,.75f); colors.disabledColor=new Color(.65f,.65f,.65f,.45f); button.colors=colors;
            Label("Caption",panel.transform,name,23,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero,Color.white,TextAnchor.MiddleCenter);
            button.onClick.AddListener(action); return button;
        }

        void Act(int index,int action)
        {
            var animal=pens[index].Current; if(animal==null) return;
            if(action==0) animal.Feed(); else if(action==1) animal.GiveWater(); else animal.Collect();
            Refresh();
        }

        static void SetBar(Image image,float value) { image.rectTransform.anchorMax=new Vector2(value/100,1); }

        void Refresh()
        {
            RefreshSupply(feedSupplies, FarmResource.Feed);
            RefreshSupply(waterSupplies, FarmResource.Water);
            for(int i=0;i<cards.Length;i++)
            {
                var a=pens[i].Current; var c=cards[i];
                c.inventory.text = "YOUR SUPPLIES   Feed " + resources.Amount(FarmResource.Feed) + "  |  Water " + resources.Amount(FarmResource.Water)
                    + "\nMilk " + resources.Amount(FarmResource.Milk) + "  |  Eggs " + resources.Amount(FarmResource.Eggs) + "  |  Wool " + resources.Amount(FarmResource.Wool);
                c.feed.interactable=a!=null && a.CanFeed; c.water.interactable=a!=null && a.CanWater; c.collect.interactable=a!=null && a.CanCollect;
                if(a==null) { c.status.text="Spawning..."; continue; }
                c.nutrition.text="Nutrition   "+a.Nutrition.ToString("F0")+" / 100";
                c.hydration.text="Hydration   "+a.Hydration.ToString("F0")+" / 100";
                c.production.text=a.ProductionStat+"   "+a.Production.ToString("F0")+"%";
                c.health.text="Health   "+a.Health.ToString("F0")+" / 100";
                SetBar(c.nutritionBar,a.Nutrition); SetBar(c.hydrationBar,a.Hydration); SetBar(c.productionBar,a.Production);
                SetBar(c.healthBar,a.Health);
                c.status.text=a.Health<=0?"No production: needs medicine":a.Ready?"Ready to collect":a.ProductionMultiplier<1?"Producing at 50%":"Producing "+a.Product.ToString().ToLowerInvariant();
                c.status.color=a.Health<=0?new Color(.75f,.28f,.18f):a.Ready?Green:a.ProductionMultiplier<1?new Color(.75f,.28f,.18f):Ink;
                c.feedback.text = a.Health <= 0 ? "Use medicine to recover; readiness is zero."
                    : resources.Amount(FarmResource.Feed) == 0 || resources.Amount(FarmResource.Water) == 0
                    ? "Out of supplies? Visit the FEED or WATER refill."
                    : a.LastAction;
            }
        }

        void RefreshSupply(Card card, FarmResource resource)
        {
            if (card == null) return;
            int amount = resources.Amount(resource);
            card.inventory.text = resource + "   " + amount + " / " + FarmResources.SupplyCapacity;
            card.feed.interactable = amount < FarmResources.SupplyCapacity;
        }
    }
}
