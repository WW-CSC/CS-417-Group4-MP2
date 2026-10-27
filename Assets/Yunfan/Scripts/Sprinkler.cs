using UnityEngine;

namespace Yunfan
{
    public class Sprinkler : MonoBehaviour
    {
        public float waterReserve = 50f;
        public Transform head;
        public Transform waterLevel;

        GridManager grid;
        Vector2Int cell;
        float timer;

        void Start()
        {
            grid = GetComponentInParent<GridManager>();
            grid.WorldToCell(transform.position, out cell);
        }

        void Update()
        {
            waterLevel.localScale = new Vector3(1f, Mathf.Max(0.01f, waterReserve / 100f), 1f);

            if (waterReserve <= 0f) return;

            head.Rotate(0f, 180f * Time.deltaTime, 0f);

            timer += Time.deltaTime;
            if (timer < 1f) return;
            timer = 0f;

            foreach (GameObject go in grid.GetNeighbors(cell, GridLayer.Ground))
            {
                if (waterReserve <= 0f) break;
                if (!go.TryGetComponent(out SoilPlot soil) || soil.moisture >= 50f) continue;

                soil.AddWater(10f);
                waterReserve = Mathf.Max(0f, waterReserve - 5f);
            }
        }

        public void AddWater(float amount)
        {
            waterReserve = Mathf.Min(100f, waterReserve + amount);
        }

        void OnTriggerEnter(Collider other)
        {
            Zijian.WaterPortion water = other.GetComponentInParent<Zijian.WaterPortion>();
            if (water == null || !water.gameObject.activeSelf) return;

            if (waterReserve >= 100f)
            {
                Hint.Show(transform, "Sprinkler is full\nBring the water back when it runs low", 1f);
                return;
            }

            AddWater(40f);
            Hint.Show(transform, "+40 Water from the ranch", 1f);
            water.gameObject.SetActive(false);
            Destroy(water.gameObject);
        }
    }
}