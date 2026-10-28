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

    [Header("Animation")]
    public Animator animator;
    public float animationBlend = 4f;

    Vector3 healthBarFullScale;
    bool dead;
    float vert;

    void Start()
    {
        health = maxHealth;
        if (goal == null) goal = FindFirstObjectByType<Goal>();
        if (healthBar != null) healthBarFullScale = healthBar.localScale;
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
    }

    void Update()
    {
        if (dead) return;
        bool moving = false;

        if (goal != null && !goal.IsDestroyed)
        {
            Vector3 toGoal = goal.transform.position - transform.position;
            toGoal.y = 0f;
            distanceToGoal = toGoal.magnitude;

            if (distanceToGoal > 0.01f)
            {
                Vector3 dir = toGoal / distanceToGoal;
                transform.rotation = Quaternion.LookRotation(dir);

                if (distanceToGoal <= attackRange)
                {
                    TryAttack(goal.TakeDamage);
                }
                else
                {
                    Fence fence = FenceAhead(dir);
                    if (fence != null)
                    {
                        TryAttack(fence.TakeDamage);
                    }
                    else
                    {
                        transform.position += dir * speed * Time.deltaTime;
                        moving = true;
                    }
                }
            }
        }

        Animate(moving);
    }

    void Animate(bool moving)
    {
        if (animator == null) return;
        vert = Mathf.MoveTowards(vert, moving ? 1f : 0f, animationBlend * Time.deltaTime);
        animator.SetFloat("Vert", vert);
        animator.SetFloat("State", 0f);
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