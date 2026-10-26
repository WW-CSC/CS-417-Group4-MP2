using System.Collections.Generic;
using UnityEngine;

// Snaps buildings to a grid and tracks what's built in each cell.
// A cell holds layers by id (e.g. "Hearth", then "Furnace" on top) for Foundation Buildings.
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    public float cellSize = 0.5f;
    public Vector3 origin = Vector3.zero;   // world position of cell (0,0); set Y to your workshop floor height
    public int width = 10;                  // cells along X
    public int depth = 10;                  // cells along Z

    readonly Dictionary<Vector2Int, Dictionary<string, GameObject>> cells =
        new Dictionary<Vector2Int, Dictionary<string, GameObject>>();

    void Awake() => Instance = this;

    public Vector2Int WorldToCell(Vector3 world)
    {
        var local = world - origin;
        return new Vector2Int(Mathf.RoundToInt(local.x / cellSize),
                              Mathf.RoundToInt(local.z / cellSize));
    }

    public Vector3 CellToWorld(Vector2Int c, float y) =>
        new Vector3(origin.x + c.x * cellSize, y, origin.z + c.y * cellSize);

    public bool InBounds(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < width && c.y < depth;

    public bool Has(Vector2Int c, string id) =>
        cells.TryGetValue(c, out var layers) && layers.ContainsKey(id);

    public GameObject Get(Vector2Int c, string id) =>
        cells.TryGetValue(c, out var layers) && layers.TryGetValue(id, out var go) ? go : null;

    // foundationId: empty string = no foundation required.
    public bool CanPlace(Vector2Int c, string id, string foundationId)
    {
        if (!InBounds(c)) return false;
        if (Has(c, id)) return false;
        if (!string.IsNullOrEmpty(foundationId) && !Has(c, foundationId)) return false;
        return true;
    }

    // Height a new building should sit at: the top of its foundation, or the grid floor.
    public float BaseY(Vector2Int c, string foundationId)
    {
        if (!string.IsNullOrEmpty(foundationId))
        {
            var f = Get(c, foundationId);
            if (f != null) return GetBounds(f).max.y;
        }
        return origin.y;
    }

    public GameObject TryPlace(Vector3 worldPos, GameObject prefab, string id, string foundationId)
    {
        var cell = WorldToCell(worldPos);
        if (!CanPlace(cell, id, foundationId)) return null;

        float y = BaseY(cell, foundationId);
        var go = Instantiate(prefab, CellToWorld(cell, y), Quaternion.identity);

        // Lift it so the bottom of its mesh sits exactly on the base, whatever its pivot.
        var b = GetBounds(go);
        go.transform.position += Vector3.up * (y - b.min.y);

        if (!cells.ContainsKey(cell)) cells[cell] = new Dictionary<string, GameObject>();
        cells[cell][id] = go;
        return go;
    }

    public static Bounds GetBounds(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return new Bounds(go.transform.position, Vector3.zero);
        var b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b;
    }

    // Draws the grid in the Scene view so you can line it up with your workshop floor.
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.6f, 0.1f, 0.6f);
        for (int x = 0; x < width; x++)
            for (int z = 0; z < depth; z++)
                Gizmos.DrawWireCube(CellToWorld(new Vector2Int(x, z), origin.y),
                                    new Vector3(cellSize, 0.01f, cellSize));
    }
}
