using UnityEngine;

namespace Yunfan
{
    public class SprinklerPad : MonoBehaviour, IToolTarget
    {
        public GameObject sprinklerPrefab;
        public GameObject label;
        public int stoneCost = 2;
        public int woodCost = 2;

        public void OnToolHit(Tool tool)
        {
            if (tool.type != ToolType.Hammer) return;

            GridManager grid = GetComponentInParent<GridManager>();
            if (!grid.WorldToCell(transform.position, out Vector2Int cell)) return;
            if (!grid.IsEmpty(cell, GridLayer.Object)) return;

            PlayerResources res = PlayerResources.Instance;
            if (res.Get(ResourceType.Stone) < stoneCost || res.Get(ResourceType.Wood) < woodCost) return;

            res.TrySpend(ResourceType.Stone, stoneCost);
            res.TrySpend(ResourceType.Wood, woodCost);
            grid.Place(sprinklerPrefab, cell, GridLayer.Object);
            label.SetActive(false);
        }
    }
}