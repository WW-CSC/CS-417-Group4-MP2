using UnityEngine;

public class Fence : MonoBehaviour
{
    public float maxHealth = 40f;
    public float health;
    public Renderer tintRenderer;

    void Awake()
    {
        health = maxHealth;
        UpdateTint();
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        UpdateTint();
        if (health <= 0f) Destroy(gameObject);
    }

    public void Repair(float amount)
    {
        health = Mathf.Min(maxHealth, health + amount);
        UpdateTint();
    }

    void UpdateTint()
    {
        if (tintRenderer != null)
            tintRenderer.material.color = Color.Lerp(Color.red, Color.white, health / maxHealth);
    }
}