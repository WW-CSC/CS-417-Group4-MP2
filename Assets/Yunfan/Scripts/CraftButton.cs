using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class CraftButton : MonoBehaviour
    {
        public TMP_Text label;
        public Transform cap;

        Recipe recipe;
        Renderer capRenderer;
        Color normalColor;
        Vector3 capRest;
        float flash;

        void Awake()
        {
            capRenderer = cap.GetComponent<Renderer>();
            normalColor = capRenderer.material.color;
            capRest = cap.localPosition;
            GetComponent<XRBaseInteractable>().selectEntered.AddListener(_ => Press());
        }

        public void Setup(Recipe r)
        {
            recipe = r;
            string input = r.fromRanch ? r.ranchInput.ToString() : r.input.ToString();
            label.text = r.inputAmount + " " + input + "\n-> " + r.outputAmount + " " + r.output;
        }

        void Press()
        {
            bool ok = recipe.fromRanch ? TradeRanch() : TradeFarm();

            capRenderer.material.color = ok ? Color.green : Color.red;
            cap.localPosition = capRest + Vector3.down * 0.02f;
            flash = 0.25f;
        }

        bool TradeFarm()
        {
            PlayerResources res = PlayerResources.Instance;
            int have = res.Get(recipe.input);
            if (!res.TrySpend(recipe.input, recipe.inputAmount))
            {
                Hint.Show(transform, $"Not enough {recipe.input} ({have}/{recipe.inputAmount})\n{HowToGet(recipe.input)}", 0.3f);
                return false;
            }
            res.Add(recipe.output, recipe.outputAmount);
            return true;
        }

        bool TradeRanch()
        {
            Zijian.FarmResources ranch = FindAnyObjectByType<Zijian.FarmResources>();
            if (ranch == null)
            {
                Hint.Show(transform, "The ranch can't be reached\nVisit the ranch first", 0.3f);
                return false;
            }

            int have = ranch.Amount(recipe.ranchInput);
            if (!ranch.TrySpend(recipe.ranchInput, recipe.inputAmount))
            {
                Hint.Show(transform, $"Not enough {recipe.ranchInput} ({have}/{recipe.inputAmount})\n{HowToGet(recipe.ranchInput)}", 0.3f);
                return false;
            }
            PlayerResources.Instance.Add(recipe.output, recipe.outputAmount);
            return true;
        }

        void Update()
        {
            if (flash <= 0f) return;
            flash -= Time.deltaTime;
            if (flash > 0f) return;

            capRenderer.material.color = normalColor;
            cap.localPosition = capRest;
        }

        static string HowToGet(ResourceType type)
        {
            string name = type.ToString();
            if (name.EndsWith("Seed")) return "Buy seeds with Coin here";
            return type switch
            {
                ResourceType.Coin => "Sell crops here to earn Coin",
                ResourceType.Apple => "Water the apple tree and pick its apples",
                ResourceType.Wood => "Chop trees with the axe",
                ResourceType.Stone => "Break boulders with the hammer",
                ResourceType.Fiber => "Cut weeds with the sickle",
                ResourceType.Fertilizer => "Trade 2 Fiber for Fertilizer here",
                _ => "Grow and harvest " + name + " on your farm",
            };
        }

        static string HowToGet(Zijian.FarmResource type)
        {
            return type switch
            {
                Zijian.FarmResource.Milk => "Collect Milk from the cows at the ranch",
                Zijian.FarmResource.Eggs => "Collect Eggs from the chickens at the ranch",
                Zijian.FarmResource.Wool => "Collect Wool from the sheep at the ranch",
                _ => "Get it at the ranch",
            };
        }
    }
}