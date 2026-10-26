using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Intermittent Instances: rocks fall from the ceiling at random times.
// The rock prefab needs a Rigidbody (gravity on), a Collider, and ideally Statted + Harvestable
// (so it can be mined for Stone) and SettleThenFreeze.
public class CaveInSpawner : MonoBehaviour
{
    public GameObject rockPrefab;
    public Vector3 areaSize = new Vector3(6f, 0f, 6f);   // flat box under the spawner
    public float dropHeight = 3f;                        // spawns this far above the spawner
    public float minInterval = 30f;
    public float maxInterval = 90f;
    public int maxAlive = 4;                             // stops the cave filling up with rocks

    readonly List<GameObject> alive = new List<GameObject>();

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

            alive.RemoveAll(g => g == null);
            if (alive.Count >= maxAlive) continue;

            var pos = transform.position + new Vector3(
                Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
                dropHeight,
                Random.Range(-areaSize.z / 2f, areaSize.z / 2f));

            alive.Add(Instantiate(rockPrefab, pos, Random.rotation));
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.up * dropHeight, areaSize + Vector3.up * 0.1f);
    }
}
