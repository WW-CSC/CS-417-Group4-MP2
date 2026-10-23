using TMPro;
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
        public TMP_Text label;

        GridManager grid;
        XRBaseInteractable interactable;

        bool emptyTilted;

        void Awake()
        {
            grid = GetComponentInParent<GridManager>();
            interactable = GetComponent<XRBaseInteractable>();
            stream.gameObject.SetActive(false);
        }

        void Update()
        {
            label.text = "Water " + Mathf.CeilToInt(waterLevel) + "%";
            label.transform.position = transform.position + Vector3.up * 0.25f;
            if (Camera.main != null)
                label.transform.rotation = Quaternion.LookRotation(
                    label.transform.position - Camera.main.transform.position);

            bool tilted = interactable.isSelected && Vector3.Angle(transform.up, Vector3.up) > 40f;
            bool pouring = tilted && waterLevel > 0f;

            bool nowEmptyTilted = tilted && waterLevel <= 0f;
            if (nowEmptyTilted && !emptyTilted) Hint.Show(transform, "The can is empty\nDip it in the canal to refill", 0.45f);
            emptyTilted = nowEmptyTilted;

            stream.gameObject.SetActive(pouring);
            if (!pouring) return;

            waterLevel = Mathf.Max(0f, waterLevel - drainPerSecond * Time.deltaTime);

            float length = 1.5f;
            if (Physics.Raycast(spoutTip.position, Vector3.down, out RaycastHit hit, 3f, ~0, QueryTriggerInteraction.Ignore))
            {
                length = hit.distance;
                if (grid.WorldToCell(hit.point, out Vector2Int cell))
                {
                    float amount = moisturePerSecond * Time.deltaTime;

                    GameObject ground = grid.Get(cell, GridLayer.Ground);
                    if (ground != null && ground.TryGetComponent(out SoilPlot soil))
                        soil.AddWater(amount);

                    GameObject obj = grid.Get(cell, GridLayer.Object);
                    if (obj != null && obj.TryGetComponent(out Sprinkler sprinkler))
                        sprinkler.AddWater(amount);
                    if (obj != null && obj.TryGetComponent(out FruitTree tree))
                        tree.Water(amount);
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