using UnityEngine;

namespace Yunfan
{
    public class SprinklerPad : MonoBehaviour, IToolTarget
    {
        public GameObject sprinklerPrefab;
        public int stoneCost = 2;
        public int woodCost = 2;

        public void OnToolHit(Tool tool)
        {
            if (tool.type != ToolType.Hammer) return;

            GridManager grid = GetComponentInParent<GridManager>();
            if (!grid.WorldToCell(transform.position, out Vector2Int cell)) return;
            if (!grid.IsEmpty(cell, GridLayer.Object)) return;

            PlayerResources res = PlayerResources.Instance;

            int stone = res.Get(ResourceType.Stone);
            int wood = res.Get(ResourceType.Wood);
            if (stone < stoneCost || wood < woodCost)
            {
                Hint.Show(transform, $"Not enough materials ({stone}/{stoneCost} Stone, {wood}/{woodCost} Wood)\nBreak boulders for Stone, chop trees for Wood");
                return;
            }

            res.TrySpend(ResourceType.Stone, stoneCost);
            res.TrySpend(ResourceType.Wood, woodCost);
            grid.Place(sprinklerPrefab, cell, GridLayer.Object);
            if (Progression.Instance != null) Progression.Instance.SprinklerBuilt();
            if (Achievements.Instance != null) Achievements.Instance.SprinklerBuilt();
        }
    }
}