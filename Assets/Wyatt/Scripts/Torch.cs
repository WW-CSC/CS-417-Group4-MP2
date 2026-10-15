using UnityEngine;

// Stats on the Statted component: Oil and Brightness (both min 0, max 100).
// Oil burns down over time (Euler), Brightness follows it, and the light dims as a signifier.
// Caretaking: Refuel() spends a resource to add Oil. Hook it to a PressableButton.
[RequireComponent(typeof(Statted))]
public class Torch : MonoBehaviour
{
    public Light torchLight;
    public float maxIntensity = 3f;
    public float burnRate = 1f;        // Oil lost per second
    public float brightnessSpeed = 50f;

    public string fuelResource = "Coal";
    public int fuelCost = 1;
    public float oilPerRefuel = 30f;

    Stat oil, brightness;

    void Start()
    {
        var s = GetComponent<Statted>();
        oil = s.Get("Oil");
        brightness = s.Get("Brightness");
        if (oil == null || brightness == null)
        {
            Debug.LogError($"{name} needs stats called 'Oil' and 'Brightness' on its Statted component.", this);
            enabled = false;
        }
    }

    void Update()
    {
        if (oil.value > 0f) oil.Add(-burnRate * Time.deltaTime);

        float target = oil.value > 0f ? 100f : 0f;
        brightness.Set(Mathf.MoveTowards(brightness.value, target, brightnessSpeed * Time.deltaTime));

        if (torchLight != null)
        {
            float flicker = 0.9f + 0.1f * Mathf.PerlinNoise(Time.time * 8f, 0f);
            torchLight.intensity = maxIntensity * brightness.Normalized * flicker;
        }
    }

    public void Refuel()
    {
        if (!ResourceManager.Instance.TryConsume(fuelResource, fuelCost)) return;
        oil.Add(oilPerRefuel);
    }
}
