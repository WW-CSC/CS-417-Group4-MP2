using UnityEngine;

[RequireComponent(typeof(Statted))]
public class Harvestable : MonoBehaviour, IHittable
{
    public string resourceGiven = "Iron Ore";
    public int resourcePerHit = 1;
    public float damagePerHit = 20f;

    // Set by OreSpawner when it creates this ore. Leave empty for hand-placed ores.
    [HideInInspector] public OreSpawner spawner;
    [HideInInspector] public GameObject sourcePrefab;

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
        if (remaining == null)
        {
            Debug.LogError($"{name} has no stat called 'Remaining' on its Statted component.", this);
            enabled = false;
            return;
        }
        remaining.Changed += OnRemainingChanged;
    }

    public void Hit()
    {
        if (remaining == null) return;
        remaining.Add(-damagePerHit);
        ResourceManager.Instance.Add(resourceGiven, resourcePerHit);
    }

    void OnRemainingChanged(Stat s)
    {
        transform.localScale = startScale * Mathf.Lerp(0.4f, 1f, s.Normalized);

        if (s.value <= s.min)   // Death
        {
            if (spawner != null)
                spawner.QueueRespawn(sourcePrefab, transform.position, transform.rotation);
                ThresholdManager.Count("OreDepleted");
            Destroy(gameObject);
        }
    }
}