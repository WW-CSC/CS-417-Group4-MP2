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
            label.text = r.inputAmount + " " + r.input + "\n-> " + r.outputAmount + " " + r.output;
        }

        void Press()
        {
            PlayerResources res = PlayerResources.Instance;
            int have = res.Get(recipe.input);
            bool ok = res.TrySpend(recipe.input, recipe.inputAmount);
            if (ok) res.Add(recipe.output, recipe.outputAmount);
            else Hint.Show(transform, $"Not enough {recipe.input} ({have}/{recipe.inputAmount})\n{HowToGet(recipe.input)}", 0.3f);

            capRenderer.material.color = ok ? Color.green : Color.red;
            cap.localPosition = capRest + Vector3.down * 0.02f;
            flash = 0.25f;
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
    }
}