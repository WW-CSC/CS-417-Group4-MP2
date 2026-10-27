using UnityEngine;

// Stats on the Statted component: Fuel, Heat, and (optional) Ash.
// Passive Stat Gain (Euler integration) + Caretaking (FeedCoal, CleanAsh) + a visual signifier.
[RequireComponent(typeof(Statted))]
public class Furnace : MonoBehaviour
{
    [Header("Burning")]
    public float burnRate = 2f;     // Fuel lost per second while burning
    public float heatRate = 10f;    // Heat gained per second while burning
    public float coolRate = 5f;     // Heat lost per second with no fuel
    public float ashRate = 1f;      // Ash gained per second while burning (if an Ash stat exists)

    [Header("Feeding (Caretaking)")]
    public string coalResource = "Coal";
    public int coalCost = 1;
    public float fuelPerCoal = 25f;

    [Header("Visuals")]
    public Renderer fireRenderer;   // the glowing part (its material needs Emission enabled)
    public Light fireLight;         // optional

    Stat fuel, heat, ash;

    void Start()
    {
        var s = GetComponent<Statted>();
        fuel = s.Get("Fuel");
        heat = s.Get("Heat");
        ash = s.Get("Ash");   // optional

        if (fuel == null || heat == null)
        {
            Debug.LogError($"{name} needs stats called 'Fuel' and 'Heat' on its Statted component.", this);
            enabled = false;
            return;
        }

        if (fireRenderer != null) fireRenderer.material.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        // Euler integration: stat += rate * dt
        if (fuel.value > 0f)
        {
            float efficiency = ash != null ? 1f - 0.5f * ash.Normalized : 1f;   // dirty furnace heats slower
            fuel.Add(-burnRate * Time.deltaTime);
            heat.Add(heatRate * efficiency * Time.deltaTime);
            if (ash != null) ash.Add(ashRate * Time.deltaTime);
        }
        else
        {
            heat.Add(-coolRate * Time.deltaTime);
        }

        // Signifier: orange glow scales with heat.
        float h = heat.Normalized;
        if (fireRenderer != null)
            fireRenderer.material.SetColor("_EmissionColor",
                Color.Lerp(Color.black, new Color(1f, 0.4f, 0.05f) * 2f, h));
        if (fireLight != null)
            fireLight.intensity = Mathf.Lerp(0f, 3f, h);
    }

    // --- Hook these up to PressableButton "On Pressed" ---

    public void FeedCoal()
    {
        if (!ResourceManager.Instance.TryConsume(coalResource, coalCost)) return;
        fuel.Add(fuelPerCoal);
    }

    public void CleanAsh()
    {
        if (ash != null) ash.Set(0f);
    }

    public bool IsHot(float minHeat) => heat != null && heat.value >= minHeat;
}
