using UnityEngine;
namespace Zijian
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class MedicineDose : MonoBehaviour
    {
        bool consumed;
        void OnTriggerEnter(Collider other)
        {
            if (consumed) return;
            var animal = other.GetComponentInParent<FarmAnimal>();
            if (animal == null || !animal.ReceiveMedicine(20)) return;
            consumed = true; GetComponent<Rigidbody>().detectCollisions = false; Destroy(gameObject);
        }
    }
}
