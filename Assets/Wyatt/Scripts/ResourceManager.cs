using System;
using System.Collections.Generic;
using UnityEngine;

// Player Resources: Iron Ore, Coal, Copper Ore, Iron Ingot, ...
public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    public event Action<string, int> Changed;   // (resource name, new amount)

    readonly Dictionary<string, int> amounts = new Dictionary<string, int>();

    void Awake() => Instance = this;

    public int Get(string res) => amounts.TryGetValue(res, out var n) ? n : 0;

    public void Add(string res, int n)
    {
        amounts[res] = Get(res) + n;
        Changed?.Invoke(res, amounts[res]);
    }

    // Returns false (and changes nothing) if the player can't afford it.
    public bool TryConsume(string res, int n)
    {
        if (Get(res) < n) return false;
        amounts[res] -= n;
        Changed?.Invoke(res, amounts[res]);
        return true;
    }

    public IEnumerable<KeyValuePair<string, int>> All => amounts;
}
