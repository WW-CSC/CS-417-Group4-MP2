using UnityEngine;
namespace Zijian
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class WaterPortion : MonoBehaviour
    {
        bool consumed;
        void OnTriggerEnter(Collider other)
        {
            if (consumed) return;
            var trough = other.GetComponentInParent<FarmBuildingStock>();
            if (trough == null || !trough.ReceiveWaterPortion(4)) return;
            consumed = true; GetComponent<Rigidbody>().detectCollisions = false; Destroy(gameObject);
        }
    }
}
