using System.Collections.Generic;
using UnityEngine;

namespace Yunfan
{
    [System.Serializable]
    public class Recipe
    {
        public ResourceType input;
        public int inputAmount;
        public ResourceType output;
        public int outputAmount;

        public Recipe() { }

        public Recipe(ResourceType input, int inputAmount, ResourceType output, int outputAmount)
        {
            this.input = input;
            this.inputAmount = inputAmount;
            this.output = output;
            this.outputAmount = outputAmount;
        }
    }

    public class TradeStall : MonoBehaviour
    {
        public CraftButton buttonPrefab;
        public int columns = 7;

        public List<Recipe> recipes = new()
        {
            new(ResourceType.Broccoli, 1, ResourceType.Coin, 4),
            new(ResourceType.Carrot, 1, ResourceType.Coin, 3),
            new(ResourceType.Cauliflower, 1, ResourceType.Coin, 4),
            new(ResourceType.Corn, 1, ResourceType.Coin, 5),
            new(ResourceType.Sunflower, 1, ResourceType.Coin, 5),
            new(ResourceType.Apple, 1, ResourceType.Coin, 2),
            new(ResourceType.Wood, 2, ResourceType.Coin, 1),
            
            new(ResourceType.Coin, 3, ResourceType.BroccoliSeed, 1),
            new(ResourceType.Coin, 2, ResourceType.CarrotSeed, 1),
            new(ResourceType.Coin, 3, ResourceType.CauliflowerSeed, 1),
            new(ResourceType.Coin, 4, ResourceType.CornSeed, 1),
            new(ResourceType.Coin, 4, ResourceType.SunflowerSeed, 1),
            
            new(ResourceType.Fiber, 2, ResourceType.Fertilizer, 1),
        };

        void Start()
        {
            for (int i = 0; i < recipes.Count; i++)
            {
                int row = i / columns;
                int col = i % columns;

                CraftButton button = Instantiate(buttonPrefab, transform);
                button.transform.localPosition = new Vector3(
                    (col - (columns - 1) / 2f) * 0.4f, 0f, -row * 0.35f);
                button.Setup(recipes[i]);
            }
        }
    }
}