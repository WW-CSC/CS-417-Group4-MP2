using UnityEngine;
using UnityEngine.UI;

namespace Zijian
{
    public sealed class FarmWorkshop : MonoBehaviour
    {
        [SerializeField] FarmResources resources;
        [SerializeField] Transform menuAnchor;
        [SerializeField] GameObject[] consumablePrefabs;
        [SerializeField] Transform[] spawnPoints;
        readonly GameObject[] active = new GameObject[3];
        static readonly string[] Recipes = { "Cheese", "Butter", "Mayonnaise", "Yarn", "Meal" };
        static readonly string[] Costs = { "2 Milk", "1 Milk", "2 Eggs", "2 Wool", "1 Milk + 1 Eggs" };
        Text inventory, feedback;
        Button[] craftButtons, dispenseButtons;
        Canvas board;
        float nextRefresh;
        public string LastMessage { get; private set; } = "Collect animal products to unlock recipes.";
        public GameObject ActiveItem(int index) => index >= 0 && index < 3 ? active[index] : null;

        void Awake()
        {
            if (resources == null || menuAnchor == null || consumablePrefabs == null || consumablePrefabs.Length != 3 || spawnPoints == null || spawnPoints.Length != 3)
            { Debug.LogError("Workshop needs inventory, menu and three item prefabs/spawn points.", this); enabled = false; return; }
            for (int i = 0; i < 3; i++) if (consumablePrefabs[i] == null || spawnPoints[i] == null)
            { Debug.LogError("Workshop item configuration is incomplete.", this); enabled = false; return; }
            Build(); Refresh();
        }
        void OnEnable() { if (board != null) board.gameObject.SetActive(true); }
        void OnDisable() { if (board != null) board.gameObject.SetActive(false); }
        void Update() { if (Time.unscaledTime >= nextRefresh) { nextRefresh = Time.unscaledTime + .1f; Refresh(); } }
        public bool Craft(int recipe)
        {
            if (recipe < 0 || recipe >= 5) return false;
            bool success = resources.TryCraft(recipe);
            LastMessage = success ? "Crafted 1 " + Recipes[recipe] + "." : "Need " + Costs[recipe] + " to craft " + Recipes[recipe] + ".";
            Refresh(); return success;
        }
        public bool Dispense(int index)
        {
            if (index < 0 || index >= 3 || active[index] != null) return false;
            if (index < 2 && !resources.TrySpend(index == 0 ? FarmResource.Feed : FarmResource.Water,1))
            { LastMessage = "Refill your " + (index == 0 ? "Feed" : "Water") + " first."; Refresh(); return false; }
            active[index] = Instantiate(consumablePrefabs[index],spawnPoints[index].position,spawnPoints[index].rotation);
            LastMessage = "Grip to grab " + new[] { "feed pellet", "water portion", "medicine" }[index] + ", then touch its target.";
            Refresh(); return true;
        }
        void Refresh()
        {
            inventory.text = "";
            for (int i = 0; i < 10; i++) inventory.text += ((FarmResource)i) + "   " + resources.Amount((FarmResource)i) + (i == 9 ? "" : "\n");
            for (int i = 0; i < 5; i++) craftButtons[i].interactable = resources.CanCraft(i);
            for (int i = 0; i < 3; i++) dispenseButtons[i].interactable = active[i] == null && (i == 2 || resources.Amount(i == 0 ? FarmResource.Feed : FarmResource.Water) > 0);
            feedback.text = LastMessage;
        }
        void Build()
        {
            board = FarmWorldUI.Board(menuAnchor,"WorkshopMenu",new Vector2(900,860),.0025f);
            var ui = board.transform;
            FarmWorldUI.Label(ui,"Title","FARM WORKSHOP",32,new Vector2(20,800),new Vector2(880,850));
            FarmWorldUI.Label(ui,"Instructions","Collect Milk, Eggs and Wool from your animals. Each recipe consumes the listed ingredients and produces 1 item.",24,new Vector2(20,710),new Vector2(880,795));
            FarmWorldUI.Label(ui,"RecipesTitle","CRAFT ONE",24,new Vector2(20,660),new Vector2(460,705));
            FarmWorldUI.Label(ui,"InventoryTitle","YOUR RESOURCES",24,new Vector2(485,660),new Vector2(880,705));
            inventory = FarmWorldUI.Label(ui,"Inventory","",22,new Vector2(485,340),new Vector2(880,660));
            craftButtons = new Button[5];
            for (int i = 0; i < 5; i++) { int index = i; craftButtons[i] = FarmWorldUI.Button(ui,"CraftButton_"+i,Recipes[i]+"  |  "+Costs[i],new Vector2(20,600-i*65),new Vector2(460,655-i*65),()=>Craft(index)); }
            FarmWorldUI.Label(ui,"PhysicalTitle","PHYSICAL CARE ITEMS — GRIP TO GRAB",24,new Vector2(20,270),new Vector2(880,325));
            dispenseButtons = new Button[3];
            for (int i = 0; i < 3; i++) { int index = i; dispenseButtons[i] = FarmWorldUI.Button(ui,"DispenseButton_"+i,new[]{"Feed (1 Feed)","Water (1 Water)","Medicine (Free)"}[i],new Vector2(20+i*290,195),new Vector2(300+i*290,258),()=>Dispense(index)); }
            FarmWorldUI.Label(ui,"CareInstructions","Feed pellet: touch an animal for Nutrition. Water: touch a built Water Trough. Medicine: touch an animal for Health. Use grip to pick up each item.",22,new Vector2(20,100),new Vector2(880,185));
            feedback = FarmWorldUI.Label(ui,"Feedback",LastMessage,23,new Vector2(20,20),new Vector2(880,95));
        }
    }
}
