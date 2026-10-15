using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class Weapon : MonoBehaviour
{
    [Header("Stats")]
    public float damage = 10f;
    public float projectileSpeed = 25f;
    public float fireInterval = 0.5f;
    public float cooldown;

    [Header("References")]
    public Projectile projectilePrefab;
    public Transform muzzle;

    Collider[] myColliders;

    void Awake()
    {
        myColliders = GetComponentsInChildren<Collider>();
        GetComponent<XRGrabInteractable>().activated.AddListener(_ => Fire());
    }

    void Update()
    {
        if (cooldown > 0f) cooldown -= Time.deltaTime;
    }

    public void Fire()
    {
        if (cooldown > 0f || projectilePrefab == null || muzzle == null) return;
        cooldown = fireInterval;

        Projectile p = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        p.damage = damage;

        Collider pc = p.GetComponent<Collider>();
        foreach (Collider c in myColliders) Physics.IgnoreCollision(pc, c);

        p.GetComponent<Rigidbody>().AddForce(muzzle.forward * projectileSpeed, ForceMode.VelocityChange);
    }

    [ContextMenu("Test: Fire")]
    void TestFire() => Fire();
}