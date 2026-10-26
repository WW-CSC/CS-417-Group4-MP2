using UnityEngine;

public class Animal : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 30f;
    public float health;
    public float speed = 1.5f;
    public float damage = 5f;
    public float attackInterval = 2f;
    public float attackCooldown;
    public float distanceToGoal;
    public int reward = 10;
    public string lootName = "Pelt";
    public int lootAmount = 1;
    public float fenceCheckDistance = 1f;            

    [Header("References")]
    public Goal goal;
    public float attackRange = 2f;
    public Transform healthBar;

    Vector3 healthBarFullScale;
    bool dead;

    void Start()
    {
        health = maxHealth;
        if (goal == null) goal = FindFirstObjectByType<Goal>();
        if (healthBar != null) healthBarFullScale = healthBar.localScale;
    }

    void Update()
    {
        if (dead || goal == null || goal.IsDestroyed) return;

        Vector3 toGoal = goal.transform.position - transform.position;
        toGoal.y = 0f;
        distanceToGoal = toGoal.magnitude;

        if (distanceToGoal <= attackRange)
        {
            TryAttack(goal.TakeDamage);
            return;
        }

        Vector3 dir = toGoal.normalized;
        transform.rotation = Quaternion.LookRotation(dir);

        Fence fence = FenceAhead(dir);
        if (fence != null)
        {
            TryAttack(fence.TakeDamage);
            return;
        }

        transform.position += dir * speed * Time.deltaTime;
    }

    void TryAttack(System.Action<float> hit)
    {
        attackCooldown -= Time.deltaTime;
        if (attackCooldown <= 0f)
        {
            hit(damage);
            attackCooldown = attackInterval;
        }
    }

    Fence FenceAhead(Vector3 dir)
    {
        Vector3 probe = transform.position + Vector3.up * 0.5f + dir * fenceCheckDistance;
        foreach (Collider c in Physics.OverlapSphere(probe, 0.5f))
        {
            Fence f = c.GetComponentInParent<Fence>();
            if (f != null) return f;
        }
        return null;
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;
        health -= amount;

        if (healthBar != null)
        {
            Vector3 s = healthBarFullScale;
            s.x *= Mathf.Clamp01(health / maxHealth);
            healthBar.localScale = s;
        }

        if (health <= 0f) Die();
    }

    void Die()
    {
        dead = true;
        if (PlayerResources.Instance != null)
        {
            PlayerResources.Instance.Add("Coins", reward);
            if (!string.IsNullOrEmpty(lootName))
                PlayerResources.Instance.Add(lootName, lootAmount);
        }
        Destroy(gameObject);
    }

    [ContextMenu("Test: Take 10 Damage")]
    void TestDamage() => TakeDamage(10f);
}