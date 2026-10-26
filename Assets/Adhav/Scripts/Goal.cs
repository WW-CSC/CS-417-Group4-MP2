using UnityEngine;
using TMPro;

public class Goal : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float health;

    [Header("Visuals (optional)")]
    public Renderer tintRenderer;   
    public TMP_Text healthLabel;    

    public bool IsDestroyed => health <= 0f;

    void Awake()
    {
        health = maxHealth;
        UpdateVisuals();
    }

    public void TakeDamage(float amount)
    {
        if (IsDestroyed) return;
        health = Mathf.Max(0f, health - amount);
        UpdateVisuals();
        if (IsDestroyed) Debug.Log("Goal destroyed - game over!");
    }

    void UpdateVisuals()
    {
        float t = health / maxHealth;
        if (tintRenderer != null) tintRenderer.material.color = Color.Lerp(Color.red, Color.white, t);
        if (healthLabel != null) healthLabel.text = $"Barn HP: {Mathf.CeilToInt(health)}";
    }

    [ContextMenu("Test: Take 10 Damage")]
    void TestDamage() => TakeDamage(10f);
}