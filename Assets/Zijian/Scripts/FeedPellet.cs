using UnityEngine;
namespace Zijian
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class FeedPellet : MonoBehaviour
    {
        bool consumed;
        void OnTriggerEnter(Collider other)
        {
            if (consumed) return;
            var animal = other.GetComponentInParent<FarmAnimal>();
            if (animal == null || !animal.ReceiveFeed(25)) return;
            consumed = true; GetComponent<Rigidbody>().detectCollisions = false; Destroy(gameObject);
        }
    }
}
