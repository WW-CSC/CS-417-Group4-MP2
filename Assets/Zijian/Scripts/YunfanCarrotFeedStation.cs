using UnityEngine;
using UnityEngine.UI;

namespace Zijian
{
    public sealed class YunfanCarrotFeedStation : MonoBehaviour
    {
        [SerializeField] Yunfan.PlayerResources crops;
        [SerializeField] FarmResources farm;
        [SerializeField] YunfanItemRestore itemRestore;
        [SerializeField] FarmRecipeUnlocks recipeUnlocks;
        Text status;
        Button convertButton;
        Text lockedHint;
        string message = "Collect farm resources to discover recipes.";
        float nextRefresh;
        public bool CanConvert => (recipeUnlocks == null || recipeUnlocks.IsUnlocked(5)) && crops != null && farm != null && crops.Get(Yunfan.ResourceType.Carrot) > 0 && farm.Amount(FarmResource.Feed) <= int.MaxValue - 2;
        public int Carrots => crops != null ? crops.Get(Yunfan.ResourceType.Carrot) : 0;
        internal void BindCrops(Yunfan.PlayerResources inventory) => crops = inventory;
        public bool CanCraftMash => (recipeUnlocks == null || recipeUnlocks.IsUnlocked(6)) && crops != null && farm != null && Carrots >= 2 && farm.Amount(FarmResource.Milk) >= 1 && farm.Amount(FarmResource.Feed) <= int.MaxValue - 5;

        public bool CraftMash()
        {
            // Check every input and the output capacity before spending from either inventory.
            if (!CanCraftMash) return false;
            crops.TrySpend(Yunfan.ResourceType.Carrot, 2);
            farm.TrySpend(FarmResource.Milk, 1);
            farm.Add(FarmResource.Feed, 5);
            message = "Crafted 5 Feed from 2 Carrots and 1 Milk.";
            Refresh();
            return true;
        }

        void Start()
        {
            if (crops == null || farm == null) { Debug.LogError("Carrot station needs both inventories.", this); enabled = false; return; }
            var board = FarmWorldUI.Board(transform, "CarrotFeedMenu", new Vector2(720, 500), .0025f);
            FarmWorldUI.Label(board.transform, "Title", "FARM CONNECTIONS", 30, new Vector2(20, 435), new Vector2(700, 490));
            convertButton = FarmWorldUI.Button(board.transform, "Convert", "Convert 1 Carrot to 2 Feed", new Vector2(20, 345), new Vector2(700, 420), () => Convert());
            lockedHint = FarmWorldUI.Label(board.transform, "LockedRecipeHint", "Harvest a crop to discover a new recipe.", 24, new Vector2(20, 345), new Vector2(700, 420));
            var restoreButton = FarmWorldUI.Button(board.transform, "Restore", "Restore Available Tools & Seed Bags", new Vector2(20, 255), new Vector2(700, 330), RestoreItems);
            restoreButton.interactable = itemRestore != null;
            FarmWorldUI.Label(board.transform, "RestoreHint", "Lost an item? Return it here. Locked items stay hidden.", 22, new Vector2(20, 200), new Vector2(700, 250));
            status = FarmWorldUI.Label(board.transform, "Status", "", 24, new Vector2(20, 20), new Vector2(700, 195));
            Refresh();
        }

        public void RestoreItems()
        {
            if (itemRestore == null) return;
            itemRestore.Restore();
            message = itemRestore.LastMessage;
            Refresh();
        }

        public bool Convert()
        {
            if (crops == null || farm == null) return false;
            if (recipeUnlocks != null && !recipeUnlocks.IsUnlocked(5))
            { message = "Recipe unavailable. Harvest a crop and watch its unlock announcement."; Refresh(); return false; }
            if (farm.Amount(FarmResource.Feed) > int.MaxValue - 2) message = "Feed storage is full. Use some feed first.";
            else if (!crops.TrySpend(Yunfan.ResourceType.Carrot, 1)) message = "Need 1 harvested carrot. Grow, water and harvest one first.";
            else
            {
                farm.Add(FarmResource.Feed, 2);
                message = "Converted 1 carrot into 2 feed. Use the workshop or animal Feed button.";
                Refresh();
                return true;
            }
            Refresh();
            return false;
        }

        void Update() { if (Time.unscaledTime >= nextRefresh) { nextRefresh = Time.unscaledTime + .2f; Refresh(); } }
        void Refresh()
        {
            bool visible = recipeUnlocks == null || recipeUnlocks.IsUnlocked(5);
            if (convertButton != null) { convertButton.gameObject.SetActive(visible); convertButton.interactable = CanConvert; }
            if (lockedHint != null) lockedHint.gameObject.SetActive(!visible);
            string notice = recipeUnlocks != null && recipeUnlocks.Announcement.Length > 0 ? recipeUnlocks.Announcement : message;
            if (status != null) status.text = $"Carrots: {crops.Get(Yunfan.ResourceType.Carrot)}   Total feed: {farm.Amount(FarmResource.Feed)}\n\n{notice}";
        }
    }
}
