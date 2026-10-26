using UnityEngine;

// For falling rocks and rubble: after landing it freezes in place, and can despawn later.
[RequireComponent(typeof(Rigidbody))]
public class SettleThenFreeze : MonoBehaviour
{
    public float settleTime = 1.5f;
    public float despawnAfter = 0f;   // seconds after freezing; 0 = stays forever

    void Start() => Invoke(nameof(Freeze), settleTime);

    void Freeze()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        if (despawnAfter > 0f) Destroy(gameObject, despawnAfter);
    }
}
