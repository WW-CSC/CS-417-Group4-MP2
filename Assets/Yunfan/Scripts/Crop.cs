using UnityEngine;

namespace Yunfan
{
    public class Crop : MonoBehaviour, IToolTarget
    {
        public float growth = 0f;
        public float health = 100f;
        public float nutrition = 0f;

        public float growPerSecond = 2.5f;
        public float wiltPerSecond = 5f;
        public float healPerSecond = 2f;
        public float nutritionDecayPerSecond = 2f;

        public ResourceType yieldType = ResourceType.Wheat;
        public int yieldAmount = 2;

        public Transform visual;
        public Color youngColor = new Color(0.3f, 0.7f, 0.2f);
        public Color matureColor = new Color(0.9f, 0.75f, 0.2f);
        public Color wiltedColor = new Color(0.4f, 0.3f, 0.15f);

        SoilPlot soil;
        Renderer rend;

        public bool IsMature => growth >= 100f;

        void Start()
        {
            rend = visual.GetComponentInChildren<Renderer>();

            GridManager grid = GetComponentInParent<GridManager>();
            if (grid.WorldToCell(transform.position, out Vector2Int cell))
            {
                GameObject ground = grid.Get(cell, GridLayer.Ground);
                if (ground != null) soil = ground.GetComponent<SoilPlot>();
            }
        }

        void Update()
        {
            if (soil == null)
            {
                Destroy(gameObject);
                return;
            }

            if (soil.moisture > 0f)
            {
                float boost = 1f + nutrition / 100f;
                growth = Mathf.Min(100f, growth + growPerSecond * boost * Time.deltaTime);
                health = Mathf.Min(100f, health + healPerSecond * Time.deltaTime);
            }
            else
            {
                health -= wiltPerSecond * Time.deltaTime;
            }

            nutrition = Mathf.Max(0f, nutrition - nutritionDecayPerSecond * Time.deltaTime);

            if (health <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            visual.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, growth / 100f);
            Color healthy = Color.Lerp(youngColor, matureColor, growth / 100f);
            rend.material.color = Color.Lerp(wiltedColor, healthy, health / 100f);
        }

        public void AddNutrition(float amount)
        {
            nutrition = Mathf.Min(100f, nutrition + amount);
        }

        public void OnToolHit(Tool tool)
        {
            if (tool.type != ToolType.Sickle || !IsMature) return;
            PlayerResources.Instance.Add(yieldType, yieldAmount);
            Destroy(gameObject);
        }
    }
}