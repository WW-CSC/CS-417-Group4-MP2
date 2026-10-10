using UnityEngine;

namespace Yunfan
{
    public class Weed : MonoBehaviour, IToolTarget
    {
        public float spread = 0f;
        public float spreadPerSecond = 2f;
        public int fiberYield = 1;

        GridManager grid;
        WildSpawner spawner;
        Vector2Int cell;

        void Start()
        {
            grid = GetComponentInParent<GridManager>();
            spawner = GetComponentInParent<WildSpawner>();
            grid.WorldToCell(transform.position, out cell);
        }

        void Update()
        {
            spread += spreadPerSecond * Time.deltaTime;

            transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.1f, spread / 100f);

            if (spread >= 100f)
            {
                spread = 0f;
                spawner.SpreadWeed(cell);
            }
        }

        public void OnToolHit(Tool tool)
        {
            if (tool.type != ToolType.Sickle) return;
            PlayerResources.Instance.Add(ResourceType.Fiber, fiberYield);
            Destroy(gameObject);
        }
    }
}