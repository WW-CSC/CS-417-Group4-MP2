using UnityEngine;

// Shatter Affordance: the pickaxe breaks a boulder into harvestable rubble.
// Needs a Statted with a stat called "Health" (min 0, max 100) and a Collider.
[RequireComponent(typeof(Statted))]
public class Boulder : MonoBehaviour, IHittable
{
    public float damagePerHit = 25f;
    public GameObject rubblePrefab;   // a prefab with Statted (Remaining) + Harvestable (e.g. gives "Stone")
    public int rubbleCount = 4;
    public float scatterRadius = 0.4f;
    public float popForce = 1.5f;

    Stat health;
    Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
        health = GetComponent<Statted>().Get("Health");
        if (health == null)
        {
            Debug.LogError($"{name} needs a stat called 'Health' on its Statted component.", this);
            enabled = false;
            return;
        }
        health.Changed += OnHealthChanged;
    }

    public void Hit()
    {
        if (health == null) return;
        health.Add(-damagePerHit);
    }

    void OnHealthChanged(Stat s)
    {
        transform.localScale = startScale * Mathf.Lerp(0.6f, 1f, s.Normalized);   // visual: cracks down in size
        if (s.value <= s.min) Shatter();
    }

    void Shatter()
    {
        for (int i = 0; i < rubbleCount; i++)
        {
            var offset = Random.insideUnitCircle * scatterRadius;
            var pos = transform.position + new Vector3(offset.x, 0.2f, offset.y);
            var rubble = Instantiate(rubblePrefab, pos, Random.rotation);

            var rb = rubble.GetComponent<Rigidbody>();
            if (rb != null) rb.AddForce((Vector3.up + new Vector3(offset.x, 0f, offset.y).normalized) * popForce, ForceMode.Impulse);
        }
        Destroy(gameObject);
    }
}
