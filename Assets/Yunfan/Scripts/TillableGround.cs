using UnityEngine;

namespace Yunfan
{
    public class TillableGround : MonoBehaviour, IToolTarget
    {
        public GameObject soilPrefab;

        GridManager grid;

        void Awake()
        {
            grid = GetComponentInParent<GridManager>();
        }

        public void OnToolHit(Tool tool)
        {
            if (tool.type != ToolType.Hoe) return;
            if (!grid.WorldToCell(tool.transform.position, out Vector2Int cell)) return;
            if (!grid.IsEmpty(cell, GridLayer.Object)) return;

            grid.Place(soilPrefab, cell, GridLayer.Ground);
        }
    }
}