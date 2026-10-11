using UnityEngine;

namespace Yunfan
{
    public class WaterChannel : MonoBehaviour
    {
        public Renderer surface;
        public float scrollSpeed = 0.3f;

        Material mat;

        void Start()
        {
            mat = surface.material;
        }

        void Update()
        {
            mat.mainTextureOffset = new Vector2(Time.time * scrollSpeed, 0f);
        }

        void OnTriggerEnter(Collider other)
        {
            WateringCan can = other.GetComponentInParent<WateringCan>();
            if (can != null) can.Refill();
        }
    }
}