using System;
using UnityEngine;

public class Stat : MonoBehaviour
{
    public string name;
    public float value = 100f;
    public float min = 0f;
    public float max = 100f;

    public event Action<Stat> Changed;

    public float Normalized => Mathf.InverseLerp(min, max, value);

    public void Set(float v)
    {
        value = Mathf.Clamp(v, min, max);
        Changed?.Invoke(this);
    }

    public void Add(float delta) => Set(value + delta);
}
