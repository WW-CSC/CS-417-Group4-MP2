using UnityEngine;

// Passive Stat Gain via Euler integration + Caretaking (refuel) + a visual signifier.
[RequireComponent(typeof(Statted))]
public class Furnace : MonoBehaviour
{
    public float burnRate = 2f;     // Fuel units lost per second
    public float heatRate = 10f;    // Heat units gained/lost per second
    public Renderer fireRenderer;   // the glowing part

    Stat fuel, heat;

    void Start()
    {
        var s = GetComponent<Statted>();
        fuel = s.Get("Fuel");
        heat = s.Get("Heat");
    }

    void Update()
    {
        // Euler integration: stat += rate * dt
        if (fuel.value > 0f)
        {
            fuel.Add(-burnRate * Time.deltaTime);
            heat.Add(heatRate * Time.deltaTime);
        }
        else
        {
            heat.Add(-heatRate * Time.deltaTime);   // cools down when out of fuel
        }

        // Signifier: orange glow scales with heat.
        if (fireRenderer != null)
            fireRenderer.material.SetColor("_EmissionColor", Color.Lerp(Color.black, new Color(1f, 0.4f, 0.05f) * 2f, heat.Normalized));
    }

    // Caretaking: call this when a coal chunk enters the furnace's fuel trigger.
    public bool AddFuel(string resource, int cost, float fuelGain)
    {
        if (!ResourceManager.Instance.TryConsume(resource, cost)) return false;
        fuel.Add(fuelGain);
        return true;
    }
}
