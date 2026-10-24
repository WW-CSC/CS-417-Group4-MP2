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
        [SerializeField] FarmRecipeUnlocks recipeUnlocks;
        [SerializeField] YunfanCarrotFeedStation carrotStation;
        [SerializeField] GameObject medicineLabel;
        readonly GameObject[] active = new GameObject[3];
        static readonly string[] Recipes = { "Cheese", "Butter", "Mayonnaise", "Yarn", "Meal", "Carrot Feed", "Carrot Mash" };
        static readonly string[] Costs = { "2 Milk", "1 Milk", "2 Eggs", "2 Wool", "1 Milk + 1 Eggs", "1 Carrot", "2 Carrots + 1 Milk" };
        Text inventory, feedback;
        Text careInstructions;
        Text lockedRecipesHint;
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
            Build();
        }
        void Start() { if (board != null) Refresh(); }
        void OnEnable() { if (board != null) board.gameObject.SetActive(true); }
        void OnDisable() { if (board != null) board.gameObject.SetActive(false); }
        void Update() { if (Time.unscaledTime >= nextRefresh) { nextRefresh = Time.unscaledTime + .1f; Refresh(); } }
        public bool Craft(int recipe)
        {
            if (recipe < 0 || recipe >= (carrotStation != null ? 7 : 5)) return false;
            if (recipeUnlocks != null && !recipeUnlocks.IsUnlocked(recipe))
            { LastMessage = "Collect ingredients and watch the unlock announcement first."; Refresh(); return false; }
            if (recipe == 5)
            {
                bool converted = carrotStation.Convert();
                LastMessage = converted ? "Crafted 2 Feed from 1 Carrot." : "Need 1 Carrot and space for 2 Feed.";
                Refresh(); return converted;
            }
            if (recipe == 6)
            {
                bool crafted = carrotStation.CraftMash();
                LastMessage = crafted ? "Crafted 5 Feed from 2 Carrots and 1 Milk." : "Need 2 Carrots, 1 Milk and space for 5 Feed.";
                Refresh(); return crafted;
            }
            bool success = resources.TryCraft(recipe);
            LastMessage = success ? "Crafted 1 " + Recipes[recipe] + "." : "Need " + Costs[recipe] + " to craft " + Recipes[recipe] + ".";
            Refresh(); return success;
        }
        public bool Dispense(int index)
        {
            if (index < 0 || index >= 3 || active[index] != null) return false;
            if (index == 2 && recipeUnlocks != null && !recipeUnlocks.MedicineUnlocked)
            { LastMessage = "This care item has not been unlocked yet."; Refresh(); return false; }
            if (index < 2 && !resources.TrySpend(index == 0 ? FarmResource.Feed : FarmResource.Water,1))
            { LastMessage = "Refill your " + (index == 0 ? "Feed" : "Water") + " first."; Refresh(); return false; }
            active[index] = Instantiate(consumablePrefabs[index],spawnPoints[index].position,spawnPoints[index].rotation);
            LastMessage = "Grip to grab " + new[] { "feed pellet", "water portion", "medicine" }[index] + ", then touch its target.";
            Refresh(); return true;
        }
        void Refresh()
        {
            inventory.text = "";
            for (int i = 0; i < 10; i++)
            {
                if (i >= 5 && recipeUnlocks != null && !recipeUnlocks.IsUnlocked(i - 5)) continue;
                inventory.text += ((FarmResource)i) + "   " + resources.Amount((FarmResource)i) + "\n";
            }
            if (carrotStation != null) inventory.text += "Carrots   " + carrotStation.Carrots;
            int shown = 0;
            float step = craftButtons.Length == 7 ? 45 : 65;
            for (int i = 0; i < craftButtons.Length; i++)
            {
                bool visible = recipeUnlocks == null || recipeUnlocks.IsUnlocked(i);
                craftButtons[i].gameObject.SetActive(visible);
                craftButtons[i].interactable = visible && (i == 6 ? carrotStation.CanCraftMash : i == 5 ? carrotStation.CanConvert : resources.CanCraft(i));
                if (!visible) continue;
                var rect = (RectTransform)craftButtons[i].transform;
                rect.offsetMin = new Vector2(20, 600 - shown * step);
                rect.offsetMax = new Vector2(460, 600 - shown * step + step - 10);
                shown++;
            }
            if (lockedRecipesHint != null) lockedRecipesHint.gameObject.SetActive(shown == 0);
            bool medicineAvailable = recipeUnlocks == null || recipeUnlocks.MedicineUnlocked;
            for (int i = 0; i < 3; i++)
            {
                bool visible = i != 2 || medicineAvailable;
                dispenseButtons[i].gameObject.SetActive(visible);
                dispenseButtons[i].interactable = visible && active[i] == null && (i == 2 || resources.Amount(i == 0 ? FarmResource.Feed : FarmResource.Water) > 0);
            }
            if (medicineLabel != null) medicineLabel.SetActive(medicineAvailable);
            careInstructions.text = "Feed pellet: touch an animal for Nutrition. Water: touch a built Water Trough. " + (medicineAvailable ? "Medicine: touch an animal for +20 Health. " : "") + "Use grip to pick up each item.";
            feedback.text = recipeUnlocks != null && recipeUnlocks.Announcement.Length > 0 ? recipeUnlocks.Announcement : LastMessage;
        }
        void Build()
        {
            board = FarmWorldUI.Board(menuAnchor,"WorkshopMenu",new Vector2(900,860),.0025f);
            var ui = board.transform;
            FarmWorldUI.Label(ui,"Title","FARM WORKSHOP",32,new Vector2(20,800),new Vector2(880,850));
            FarmWorldUI.Label(ui,"Instructions",carrotStation != null ? "Collect animal products and harvest crops to discover recipes. Unlocked recipes consume the listed ingredients." : "Collect Milk, Eggs and Wool from your animals. Each recipe consumes the listed ingredients and produces 1 item.",24,new Vector2(20,710),new Vector2(880,795));
            FarmWorldUI.Label(ui,"RecipesTitle","CRAFT ONE",24,new Vector2(20,660),new Vector2(460,705));
            FarmWorldUI.Label(ui,"InventoryTitle","YOUR RESOURCES",24,new Vector2(485,660),new Vector2(880,705));
            inventory = FarmWorldUI.Label(ui,"Inventory","",22,new Vector2(485,330),new Vector2(880,660));
            craftButtons = new Button[carrotStation != null ? 7 : 5];
            float step = craftButtons.Length == 7 ? 45 : 65;
            for (int i = 0; i < craftButtons.Length; i++) { int index = i; craftButtons[i] = FarmWorldUI.Button(ui,"CraftButton_"+i,Recipes[i]+"  |  "+Costs[i],new Vector2(20,600-i*step),new Vector2(460,600-i*step+step-10),()=>Craft(index)); }
            lockedRecipesHint = FarmWorldUI.Label(ui,"LockedRecipesHint","No recipes discovered yet.\nCollect animal products or harvest crops to unlock them.",24,new Vector2(20,360),new Vector2(460,650));
            FarmWorldUI.Label(ui,"PhysicalTitle","PHYSICAL CARE ITEMS — GRIP TO GRAB",24,new Vector2(20,270),new Vector2(880,325));
            dispenseButtons = new Button[3];
            for (int i = 0; i < 3; i++) { int index = i; dispenseButtons[i] = FarmWorldUI.Button(ui,"DispenseButton_"+i,new[]{"Feed (1 Feed)","Water (1 Water)","Medicine (Free)"}[i],new Vector2(20+i*290,195),new Vector2(300+i*290,258),()=>Dispense(index)); }
            careInstructions = FarmWorldUI.Label(ui,"CareInstructions","",22,new Vector2(20,100),new Vector2(880,185));
            feedback = FarmWorldUI.Label(ui,"Feedback",LastMessage,23,new Vector2(20,20),new Vector2(880,95));
        }
    }
}
