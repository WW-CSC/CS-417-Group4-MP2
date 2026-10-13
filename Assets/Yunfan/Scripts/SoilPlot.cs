using UnityEngine;

namespace Yunfan
{
    public class SoilPlot : MonoBehaviour
    {
        public float moisture = 30f;
        public float maxMoisture = 100f;
        public float dryPerSecond = 1f;
        public Color dryColor = new Color(0.55f, 0.40f, 0.25f);
        public Color wetColor = new Color(0.22f, 0.13f, 0.07f);

        Renderer rend;

        void Awake()
        {
            rend = GetComponentInChildren<Renderer>();
        }

        void Update()
        {
            moisture = Mathf.Max(0f, moisture - dryPerSecond * Time.deltaTime);
            rend.material.color = Color.Lerp(dryColor, wetColor, moisture / maxMoisture);
        }

        public void AddWater(float amount)
        {
            moisture = Mathf.Min(maxMoisture, moisture + amount);
        }
    }
}