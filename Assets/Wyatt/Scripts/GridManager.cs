using System.Collections.Generic;
using UnityEngine;

// Snaps positions to a grid and tracks what is built in each cell.
// A cell can hold several layers (e.g. "Hearth" then "Furnace" on top) for Foundation Buildings.
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    public float cellSize = 0.5f;
    public Vector3 origin = Vector3.zero;   // world position of the grid's corner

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

    public bool Has(Vector2Int c, string id) =>
        cells.TryGetValue(c, out var layers) && layers.ContainsKey(id);

    // foundationId: empty string means no foundation is required.
    public bool CanPlace(Vector2Int c, string id, string foundationId)
    {
        if (Has(c, id)) return false;
        if (!string.IsNullOrEmpty(foundationId) && !Has(c, foundationId)) return false;
        return true;
    }

    public GameObject TryPlace(Vector3 worldPos, GameObject prefab, string id, string foundationId)
    {
        var cell = WorldToCell(worldPos);
        if (!CanPlace(cell, id, foundationId)) return null;

        var go = Instantiate(prefab, CellToWorld(cell, worldPos.y), Quaternion.identity);

        if (!cells.ContainsKey(cell)) cells[cell] = new Dictionary<string, GameObject>();
        cells[cell][id] = go;
        return go;
    }
}
