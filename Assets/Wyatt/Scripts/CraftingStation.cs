using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[Serializable]
public class RecipeItem
{
    public string resource = "Iron Ore";
    public int amount = 1;
}

[Serializable]
public class Recipe
{
    public string recipeName = "Iron Ingot";
    public List<RecipeItem> inputs = new List<RecipeItem>();
    public List<RecipeItem> outputs = new List<RecipeItem>();
    public float craftSeconds = 3f;
    public float minFurnaceHeat = 0f;   // 0 = no furnace needed (anvil). >0 = furnace must be this hot.
    public GameObject prefabToSpawn;
}

// Use one on the furnace (smelting recipes) and one on the anvil (forging recipes).
// Needs a Statted with a stat called "Progress" (min 0, max 100).
[RequireComponent(typeof(Statted))]
public class CraftingStation : MonoBehaviour
{
    public List<Recipe> recipes = new List<Recipe>();
    public Furnace furnace;            // only needed for recipes with minFurnaceHeat > 0
    public Transform progressBar;      // optional: a thin cube, scaled along X as Progress fills
    public TMP_Text statusLabel;       // optional: shows "Need 2 Iron Ore" etc.
    public TMP_Text[] buttonLabels;    // optional: label i is auto-filled with recipe i's description
    public string counterName;

    Stat progress;
    Recipe current;
    bool crafting;
    Vector3 barFullScale;

    void Start()
    {
        progress = GetComponent<Statted>().Get("Progress");
        if (progress == null)
        {
            Debug.LogError($"{name} needs a stat called 'Progress' on its Statted component.", this);
            enabled = false;
            return;
        }

        if (progressBar != null) barFullScale = progressBar.localScale;
        progress.Changed += _ => UpdateBar();
        UpdateBar();

        for (int i = 0; i < buttonLabels.Length && i < recipes.Count; i++)
            if (buttonLabels[i] != null) buttonLabels[i].text = Describe(recipes[i]);
    }

    // Hook this to a PressableButton: On Pressed -> CraftingStation.Craft, with the recipe number (0, 1, 2...).
    public void Craft(int index)
    {
        if (index < 0 || index >= recipes.Count) return;
        if (crafting) { Say("Busy..."); return; }

        var r = recipes[index];

        if (r.minFurnaceHeat > 0f && (furnace == null || !furnace.IsHot(r.minFurnaceHeat)))
        {
            Say("Furnace isn't hot enough");
            return;
        }

        foreach (var i in r.inputs)
        {
            if (ResourceManager.Instance.Get(i.resource) < i.amount)
            {
                Say($"Need {i.amount} {i.resource}");
                return;
            }
        }

        foreach (var i in r.inputs) ResourceManager.Instance.TryConsume(i.resource, i.amount);

        current = r;
        crafting = true;
        progress.Set(0f);
        Say($"Making {r.recipeName}...");
    }

    void Update()
    {
        if (!crafting) return;

        // Euler integration again: Progress fills over the recipe's craft time.
        progress.Add(100f / Mathf.Max(0.1f, current.craftSeconds) * Time.deltaTime);

        if (progress.value >= progress.max) Finish();
    }

    void Finish()
    {
        foreach (var o in current.outputs){
            ResourceManager.Instance.Add(o.resource, o.amount);
            PlayerResources.Instance.Add(o.resource, o.amount);
        }
        if(current.prefabToSpawn != null)
        {
            GameObject spawnedObj = Instantiate(current.prefabToSpawn);
        }
        Say($"{current.recipeName} done!");
        ThresholdManager.Count("Smelted");
        crafting = false;
        current = null;
        progress.Set(0f);
    }

    void UpdateBar()
    {
        if (progressBar == null) return;
        var rend = progressBar.GetComponent<Renderer>();
        if (rend != null) rend.material.color = Color.Lerp(Color.red, Color.green, progress.Normalized);
        var s = barFullScale;
        s.x = Mathf.Max(0.001f, barFullScale.x * progress.Normalized);
        progressBar.localScale = s;
    }

    string Describe(Recipe r)
    {
        var ins = string.Join(" + ", r.inputs.ConvertAll(i => $"{i.amount} {i.resource}"));
        var outs = string.Join(" + ", r.outputs.ConvertAll(o => $"{o.amount} {o.resource}"));
        return $"{outs}\n<size=60%>{ins}</size>";
    }

    void Say(string msg)
    {
        if (statusLabel != null) statusLabel.text = msg;
        else Debug.Log(msg);
    }
}
