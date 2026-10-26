using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    public event Action<string, int> Changed;   

    readonly Dictionary<string, int> amounts = new Dictionary<string, int>();

    void Awake() => Instance = this;

    public int Get(string res) => amounts.TryGetValue(res, out var n) ? n : 0;

    public void Add(string res, int n)
    {
        Debug.Log($"Resource added: '{res}' x{n}");
        amounts[res] = Get(res) + n;
        Changed?.Invoke(res, amounts[res]);
    }

    public bool TryConsume(string res, int n)
    {
        if (Get(res) < n) return false;
        amounts[res] -= n;
        Changed?.Invoke(res, amounts[res]);
        return true;
    }

    public IEnumerable<KeyValuePair<string, int>> All => amounts;
}
