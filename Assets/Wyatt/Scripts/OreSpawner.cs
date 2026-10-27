using System.Collections;
using UnityEngine;

[System.Serializable]
public class SpawnEntry
{
    public GameObject prefab;
    public int count = 3;
}

public class OreSpawner : MonoBehaviour
{
    public SpawnEntry[] entries;
    public Vector3 areaSize = new Vector3(6f, 0f, 6f);
    public LayerMask groundLayer;
    [Header("Respawn")]
    public bool respawn = true;
    public float minRespawnDelay = 20f;   // seconds
    public float maxRespawnDelay = 40f;
    public bool respawnInPlace = true;    // false = reappears at a new random spot

    void Start()
    {
        foreach (var e in entries)
            for (int i = 0; i < e.count; i++)
                SpawnOne(e.prefab, RandomPoint(), Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
    }

    Vector3 RandomPoint()
    {
        return transform.position + new Vector3(
            Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
            0f,
            Random.Range(-areaSize.z / 2f, areaSize.z / 2f));
    }

    void SpawnOne(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        var go = Instantiate(prefab, pos, rot);
        SnapToGround(go);
        var h = go.GetComponent<Harvestable>();
        if (h != null)
        {
            h.spawner = this;
            h.sourcePrefab = prefab;
        }
    }

    void SnapToGround(GameObject go)
    {
        var origin = go.transform.position + Vector3.up * 1f;
        if(!Physics.Raycast(origin, Vector3.down, out var hit, 20f, groundLayer)) return;
        var rends = go.GetComponentsInChildren<Renderer>();
        if(rends.Length == 0) { go.transform.position = hit.point; return; }
        var b = rends[0].bounds;
        foreach (var r in rends)b.Encapsulate(r.bounds);
    }

    // Called by Harvestable when an ore is depleted.
    public void QueueRespawn(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        if (!respawn) return;
        StartCoroutine(RespawnAfterDelay(prefab, pos, rot));
    }

    IEnumerator RespawnAfterDelay(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        yield return new WaitForSeconds(Random.Range(minRespawnDelay, maxRespawnDelay));
        SpawnOne(prefab, respawnInPlace ? pos : RandomPoint(), rot);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, areaSize + Vector3.up * 0.1f);
    }
}