using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class WateringCan : MonoBehaviour
    {
        public float waterLevel = 100f;
        public float drainPerSecond = 5f;
        public float moisturePerSecond = 25f;
        public Transform spoutTip;
        public Transform stream;

        GridManager grid;
        XRBaseInteractable interactable;

        void Awake()
        {
            grid = GetComponentInParent<GridManager>();
            interactable = GetComponent<XRBaseInteractable>();
            stream.gameObject.SetActive(false);
        }

        void Update()
        {
            bool pouring = interactable.isSelected && waterLevel > 0f && Vector3.Angle(transform.up, Vector3.up) > 40f;

            stream.gameObject.SetActive(pouring);
            if (!pouring) return;

            waterLevel = Mathf.Max(0f, waterLevel - drainPerSecond * Time.deltaTime);

            float length = 1.5f;
            if (Physics.Raycast(spoutTip.position, Vector3.down, out RaycastHit hit, 3f, ~0, QueryTriggerInteraction.Ignore))
            {
                length = hit.distance;
                if (grid.WorldToCell(hit.point, out Vector2Int cell))
                {
                    GameObject go = grid.Get(cell, GridLayer.Ground);
                    if (go != null && go.TryGetComponent(out SoilPlot soil))
                        soil.AddWater(moisturePerSecond * Time.deltaTime);
                    GameObject obj = grid.Get(cell, GridLayer.Object);
                    if (obj != null && obj.TryGetComponent(out Sprinkler sprinkler))
                        sprinkler.AddWater(moisturePerSecond * Time.deltaTime);
                }
            }

            stream.SetPositionAndRotation(spoutTip.position + Vector3.down * (length * 0.5f), Quaternion.identity);
            stream.localScale = new Vector3(0.02f, length * 0.5f, 0.02f);
        }

        public void Refill()
        {
            waterLevel = 100f;
        }
    }
}