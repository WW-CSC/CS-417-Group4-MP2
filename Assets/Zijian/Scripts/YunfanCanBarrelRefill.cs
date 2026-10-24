using UnityEngine;

namespace Zijian
{
    public sealed class YunfanCanBarrelRefill : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            var can = other.GetComponentInParent<Yunfan.WateringCan>();
            if (can == null || can.waterLevel >= 100f) return;
            can.Refill();
            Yunfan.Hint.Show(transform, "Watering can refilled to 100%", .7f);
        }
    }
}
