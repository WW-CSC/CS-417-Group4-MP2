using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

public class PlayerResources : MonoBehaviour
{
    public static PlayerResources Instance { get; private set; }

    public TMP_Text display;

    public ResourceAmount[] startingResources =
    {
        new ResourceAmount { name = "Coins",   amount = 0 },
        new ResourceAmount { name = "Bullets", amount = 20 },
    };

    readonly Dictionary<string, int> amounts = new Dictionary<string, int>();
    readonly Dictionary<string, int> earned  = new Dictionary<string, int>();

    void Awake()
    {
        Instance = this;
        foreach (ResourceAmount r in startingResources)
            if (!string.IsNullOrEmpty(r.name)) amounts[r.name] = r.amount;
        UpdateDisplay();
    }

    public int Get(string name) => amounts.TryGetValue(name, out int v) ? v : 0;
    public int GetEarned(string name) => earned.TryGetValue(name, out int v) ? v : 0;

    public void Add(string name, int amount)
    {
        amounts[name] = Get(name) + amount;
        if (amount > 0) earned[name] = GetEarned(name) + amount;
        UpdateDisplay();
    }

    public bool Spend(string name, int amount)
    {
        if (Get(name) < amount) return false;
        amounts[name] -= amount;
        UpdateDisplay();
        return true;
    }

    void UpdateDisplay()
    {
        if (display == null) return;
        var sb = new StringBuilder();
        foreach (var kv in amounts) sb.AppendLine($"{kv.Key}: {kv.Value}");
        display.text = sb.ToString();
    }
}