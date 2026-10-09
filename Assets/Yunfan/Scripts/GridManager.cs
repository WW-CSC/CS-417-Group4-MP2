using System.Collections.Generic;
using UnityEngine;

namespace Yunfan
{
    public enum GridLayer { Ground, Object }

    public class GridManager : MonoBehaviour
    {
        public static GridManager Instance { get; private set; }

        public int width = 10;
        public int height = 10;
        public float cellSize = 1f;

        public Vector3 localOrigin = new Vector3(-5f, 0f, -5f);

        readonly Dictionary<Vector2Int, GameObject> ground = new();
        readonly Dictionary<Vector2Int, GameObject> objects = new();

        public static readonly Vector2Int[] Directions =
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };

        void Awake()
        {
            Instance = this;
        }

        Dictionary<Vector2Int, GameObject> Map(GridLayer layer)
        {
            return layer == GridLayer.Ground ? ground : objects;
        }

        public bool InBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;
        }

        public bool WorldToCell(Vector3 worldPos, out Vector2Int cell)
        {
            Vector3 local = transform.InverseTransformPoint(worldPos) - localOrigin;
            cell = new Vector2Int(
                Mathf.FloorToInt(local.x / cellSize),
                Mathf.FloorToInt(local.z / cellSize));
            return InBounds(cell);
        }

        public Vector3 CellToWorld(Vector2Int cell)
        {
            Vector3 local = localOrigin + new Vector3((cell.x + 0.5f) * cellSize, 0f, (cell.y + 0.5f) * cellSize);
            return transform.TransformPoint(local);
        }
        public GameObject Get(Vector2Int cell, GridLayer layer)
        {
            var map = Map(layer);
            if (map.TryGetValue(cell, out GameObject go))
            {
                if (go != null) return go;
                map.Remove(cell);
            }
            return null;
        }

        public bool IsEmpty(Vector2Int cell, GridLayer layer)
        {
            return InBounds(cell) && Get(cell, layer) == null;
        }

        public GameObject Place(GameObject prefab, Vector2Int cell, GridLayer layer)
        {
            if (!IsEmpty(cell, layer)) return null;
            GameObject go = Instantiate(prefab, CellToWorld(cell), transform.rotation, transform);
            Map(layer)[cell] = go;
            return go;
        }

        public void Remove(Vector2Int cell, GridLayer layer)
        {
            GameObject go = Get(cell, layer);
            if (go == null) return;
            Map(layer).Remove(cell);
            Destroy(go);
        }

        public List<GameObject> GetNeighbors(Vector2Int cell, GridLayer layer)
        {
            var result = new List<GameObject>();
            foreach (Vector2Int dir in Directions)
            {
                GameObject go = Get(cell + dir, layer);
                if (go != null) result.Add(go);
            }
            return result;
        }

        void OnDrawGizmos()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = Color.yellow;
            Vector3 o = localOrigin + Vector3.up * 0.02f;
            for (int x = 0; x <= width; x++)
            {
                Vector3 a = o + new Vector3(x * cellSize, 0f, 0f);
                Gizmos.DrawLine(a, a + new Vector3(0f, 0f, height * cellSize));
            }
            for (int z = 0; z <= height; z++)
            {
                Vector3 a = o + new Vector3(0f, 0f, z * cellSize);
                Gizmos.DrawLine(a, a + new Vector3(width * cellSize, 0f, 0f));
            }
        }
    }
}