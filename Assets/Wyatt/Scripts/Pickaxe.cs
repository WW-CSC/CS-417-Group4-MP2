using UnityEngine;

// Put on the pickaxe. The head needs a Collider (not a trigger) and a Rigidbody on the pickaxe.
public class Pickaxe : MonoBehaviour
{
    public Transform head;            // the tip/head of the pickaxe
    public float minHitSpeed = 1.5f;  // m/s; a light tap does nothing
    public float cooldown = 0.4f;

    Vector3 lastPos;
    float speed;
    float nextAllowed;

    void Start() => lastPos = head.position;

    void FixedUpdate()
    {
        speed = (head.position - lastPos).magnitude / Time.fixedDeltaTime;
        lastPos = head.position;
    }

    void OnCollisionEnter(Collision c)
    {
        float speed = c.relativeVelocity.magnitude;
        if (Time.time < nextAllowed || speed < minHitSpeed) return;
        var h = c.collider.GetComponentInParent<Harvestable>();
        if (h == null) return;
        Debug.Log($"Trage Found)");
        nextAllowed = Time.time + cooldown;
        h.Hit();
    }
}
