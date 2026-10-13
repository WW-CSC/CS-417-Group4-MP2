using UnityEngine;
using UnityEngine.UI;

namespace Zijian
{
    public sealed class FarmBuildingStock : MonoBehaviour
    {
        public const int Capacity = 12;
        [SerializeField, Range(0,Capacity)] int stock;
        FarmBuildPiece piece;
        FarmResources resources;
        FarmGridBuilder grid;
        Canvas board;
        Text stat, activity;
        Button load;
        float nextRefresh;
        Collider body;
        public int Stock => stock;
        public bool Initialized => grid != null && resources != null;
        public FarmBuildKind Kind => piece.Kind;
        public string LastTransfer { get; private set; } = "Waiting for a neighboring supplier.";
        public string StatName => Kind switch
        {
            FarmBuildKind.FeedTrough => "FeedStock",
            FarmBuildKind.WaterTrough => "WaterReserve",
            FarmBuildKind.CowBarn => "BarnFoodReserve",
            FarmBuildKind.ChickenCoop => "CoopFoodReserve",
            _ => "ShelterWaterReserve"
        };

        public void Initialize(FarmResources inventory, FarmGridBuilder owner)
        {
            resources = inventory; grid = owner; piece = GetComponent<FarmBuildPiece>(); body = GetComponent<Collider>();
            if (board != null) return;
            board = FarmWorldUI.Board(transform,"BuildingStatus",new Vector2(400,190),.003f);
            FarmWorldUI.Label(board.transform,"Title",FarmBuildPiece.DisplayName(Kind),24,new Vector2(12,146),new Vector2(388,182));
            stat = FarmWorldUI.Label(board.transform,"Stock","",24,new Vector2(12,104),new Vector2(388,144));
            activity = FarmWorldUI.Label(board.transform,"Activity","",18,new Vector2(12,49),new Vector2(388,104));
            if (Kind == FarmBuildKind.FeedTrough || Kind == FarmBuildKind.WaterTrough)
                load = FarmWorldUI.Button(board.transform,"LoadStockButton","Load +4 (cost 1 " + (Kind == FarmBuildKind.FeedTrough ? "Feed" : "Water") + ")",new Vector2(12,8),new Vector2(388,46),()=>LoadFromInventory());
            Refresh();
        }
        void OnEnable() { if (board != null) board.gameObject.SetActive(true); }
        void OnDisable() { if (board != null) board.gameObject.SetActive(false); }
        void LateUpdate()
        {
            if (board == null) return;
            board.transform.position = new Vector3(body.bounds.center.x,body.bounds.max.y + .42f,body.bounds.center.z);
            var camera = Camera.main;
            if (camera != null)
            {
                var toward = camera.transform.position - board.transform.position;
                if (toward.sqrMagnitude > .01f) board.transform.rotation = Quaternion.LookRotation(-toward);
            }
            if (Time.unscaledTime >= nextRefresh) { nextRefresh = Time.unscaledTime + .1f; Refresh(); }
        }
        void Refresh()
        {
            stat.text = StatName + "  " + stock + " / " + Capacity;
            activity.text = LastTransfer;
            if (load != null) load.interactable = stock < Capacity && resources.Amount(Kind == FarmBuildKind.FeedTrough ? FarmResource.Feed : FarmResource.Water) > 0;
        }
        public bool LoadFromInventory()
        {
            if (!Initialized || stock >= Capacity || (Kind != FarmBuildKind.FeedTrough && Kind != FarmBuildKind.WaterTrough)) return false;
            var resource = Kind == FarmBuildKind.FeedTrough ? FarmResource.Feed : FarmResource.Water;
            if (!resources.TrySpend(resource,1)) return false;
            stock = Mathf.Min(Capacity,stock + 4); LastTransfer = "Loaded from your " + resource + "."; Refresh(); return true;
        }
        public bool ReceiveWaterPortion(int amount)
        {
            if (!Initialized || !isActiveAndEnabled || Kind != FarmBuildKind.WaterTrough || amount <= 0 || stock >= Capacity) return false;
            stock += Mathf.Min(amount,Capacity - stock); LastTransfer = "Water portion received by contact."; Refresh(); return true;
        }
        public bool TransferOneTo(FarmBuildingStock receiver)
        {
            if (!Initialized || !isActiveAndEnabled || receiver == null || !receiver.Initialized || !receiver.isActiveAndEnabled || grid != receiver.grid || stock <= 0 || receiver.stock >= Capacity) return false;
            if (grid.BuildingAt(piece.Cell) != piece || grid.BuildingAt(receiver.piece.Cell) != receiver.piece) return false;
            if (Mathf.Abs(piece.Cell.x - receiver.piece.Cell.x) + Mathf.Abs(piece.Cell.y - receiver.piece.Cell.y) != 1) return false;
            bool match = Kind == FarmBuildKind.FeedTrough && (receiver.Kind == FarmBuildKind.CowBarn || receiver.Kind == FarmBuildKind.ChickenCoop)
                || Kind == FarmBuildKind.WaterTrough && receiver.Kind == FarmBuildKind.SheepShelter;
            if (!match) return false;
            stock--; receiver.stock++;
            LastTransfer = "Sent 1 to " + FarmBuildPiece.DisplayName(receiver.Kind) + ".";
            receiver.LastTransfer = "Received 1 from " + FarmBuildPiece.DisplayName(Kind) + ".";
            Refresh(); receiver.Refresh(); return true;
        }
    }
}
