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
            if (animal == null || !animal.ReceiveFeed(animal.FeedPelletNutrition)) return;
            consumed = true; GetComponent<Rigidbody>().detectCollisions = false; Destroy(gameObject);
        }
    }
}
