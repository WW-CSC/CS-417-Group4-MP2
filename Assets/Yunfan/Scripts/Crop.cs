using System.Collections.Generic;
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
        public ResourceType yieldType = ResourceType.Broccoli;
        public int yieldAmount = 2;
        public float fullScale = 0.5f;

        Transform visual;
        Transform nutritionMarker;
        readonly List<GameObject> stages = new();
        GameObject deadModel;
        GameObject shown;
        Renderer[] renderers;
        SoilPlot soil;
        bool dead;

        public bool IsMature => !dead && growth >= 100f;

        void Awake()
        {
            visual = transform.Find("Visual");
            visual.localPosition = Vector3.up * 0.05f;

            foreach (Transform child in visual)
            {
                if (child.name.Contains("Dead")) deadModel = child.gameObject;
                else stages.Add(child.gameObject);
            }
            stages.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            renderers = visual.GetComponentsInChildren<Renderer>(true);

            nutritionMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            Destroy(nutritionMarker.GetComponent<Collider>());
            nutritionMarker.SetParent(transform, false);
            nutritionMarker.localPosition = Vector3.up * 0.6f;
            nutritionMarker.GetComponent<Renderer>().material.color = new Color(0.3f, 1f, 0.3f);
        }

        void Start()
        {
            GridManager grid = GetComponentInParent<GridManager>();
            if (grid.WorldToCell(transform.position, out Vector2Int cell))
            {
                GameObject ground = grid.Get(cell, GridLayer.Ground);
                if (ground != null) soil = ground.GetComponent<SoilPlot>();
            }
            Refresh();
        }

        void Update()
        {
            if (dead) return;

            if (soil == null)
            {
                Destroy(gameObject);
                return;
            }

            if (soil.moisture > 0f)
            {
                float boost = 1f + 2 * nutrition / 100f;
                growth = Mathf.Min(100f, growth + growPerSecond * boost * Time.deltaTime);
                health = Mathf.Min(100f, health + 2f * Time.deltaTime);
            }
            else
            {
                health -= wiltPerSecond * Time.deltaTime;
            }

            nutrition = Mathf.Max(0f, nutrition - 2f * Time.deltaTime);

            if (health <= 0f)
            {
                Die();
                return;
            }

            Refresh();
        }

        void Refresh()
        {
            float t = growth / 100f;

            int last = stages.Count - 1;
            int stage = IsMature ? last : Mathf.Clamp((int)(t * last), 0, Mathf.Max(0, last - 1));
            Show(stages[stage]);

            visual.localScale = Vector3.one * (fullScale * Mathf.Lerp(0.5f, 1f, t));

            Tint(Color.Lerp(new Color(0.55f, 0.4f, 0.2f), Color.white, health / 100f));

            nutritionMarker.gameObject.SetActive(nutrition > 0.5f);
            nutritionMarker.localScale = Vector3.one * Mathf.Lerp(0.04f, 0.12f, nutrition / 100f);
        }

        void Die()
        {
            dead = true;
            nutritionMarker.gameObject.SetActive(false);
            if (deadModel == null)
            {
                Destroy(gameObject);
                return;
            }
            Show(deadModel);
            Tint(Color.white);
            Destroy(gameObject, 4f);
        }

        void Show(GameObject model)
        {
            if (shown == model) return;
            shown = model;
            foreach (GameObject s in stages) s.SetActive(s == model);
            if (deadModel != null) deadModel.SetActive(deadModel == model);
        }

        void Tint(Color color)
        {
            foreach (Renderer r in renderers) r.material.color = color;
        }

        public void AddNutrition(float amount)
        {
            nutrition = Mathf.Min(100f, nutrition + amount);
        }

        public void OnToolHit(Tool tool)
        {
            if (tool.type != ToolType.Sickle || dead) return;

            if (!IsMature)
            {
                Hint.Show(transform, "Not ripe yet, still growing\nKeep the soil wet and come back later", 0.8f);
                return;
            }

            PlayerResources.Instance.Add(yieldType, yieldAmount);
            Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            Zijian.MedicineDose dose = other.GetComponentInParent<Zijian.MedicineDose>();
            if (dose == null || !dose.gameObject.activeSelf) return;

            if (Progression.Instance != null && !Progression.Instance.RanchHelp)
            {
                Hint.Show(transform, "Your farm isn't ready for ranch help yet\nBuild a sprinkler first", 0.8f);
                return;
            }

            if (dead)
            {
                Hint.Show(transform, "Too late, this crop has died\nUse medicine on a living crop instead", 0.8f);
                return;
            }

            health = Mathf.Min(100f, health + 40f);
            Hint.Show(transform, "+40 Health from ranch medicine", 0.8f);
            dose.gameObject.SetActive(false);
            Destroy(dose.gameObject);
        }
    }
}