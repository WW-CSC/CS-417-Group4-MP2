using System.Resources;
using UnityEngine;

// Harvesting + Death + a visual signifier for the "Remaining" stat.
[RequireComponent(typeof(Statted))]
public class Harvestable : MonoBehaviour
{
    public string resourceGiven = "Iron Ore";
    public int resourcePerHit = 1;
    public float damagePerHit = 20f;

    Statted statted;
    Stat remaining;
    Vector3 startScale;

    void Awake()
    {
        statted = GetComponent<Statted>();
        startScale = transform.localScale;
    }

    void Start()
    {
        remaining = statted.Get("Remaining");
        remaining.Changed += OnRemainingChanged;
    }

    // Called by the Pickaxe when a hard enough swing connects.
    public void Hit()
    {
        remaining.Add(-damagePerHit);                         // stat goes down
        ResourceManager.Instance.Add(resourceGiven, resourcePerHit); // resource goes up
    }

    void OnRemainingChanged(Stat s)
    {
        // Visual indication: the vein shrinks as it's mined out.
        transform.localScale = startScale * Mathf.Lerp(0.4f, 1f, s.Normalized);

        if (s.value <= s.min)      // Death
            Destroy(gameObject);
    }
}
