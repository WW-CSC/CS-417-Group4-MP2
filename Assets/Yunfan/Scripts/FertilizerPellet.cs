using UnityEngine;

namespace Yunfan
{
    public class FertilizerPellet : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            Crop crop = other.GetComponentInParent<Crop>();
            if (crop == null) return;

            crop.AddNutrition(50f);
            Destroy(gameObject);
        }
    }
}