using System.Collections.Generic;
using UnityEngine;

namespace Zijian
{
    public sealed class FarmHaySpawner : MonoBehaviour
    {
        [SerializeField] FarmResources resources;
        [SerializeField] FarmHayBundle hayPrefab;
        [SerializeField] Transform[] spawnPoints;
        [SerializeField] Vector2 spawnDelayRange = new Vector2(8, 16);
        readonly Dictionary<int, FarmHayBundle> alive = new Dictionary<int, FarmHayBundle>();
        float nextSpawnTime;
        public int AliveCount => alive.Count;
        public float LastSpawnTime { get; private set; }
        public float LastDelay { get; private set; }
        public int SpawnCount { get; private set; }

        void Start()
        {
            if (resources == null || hayPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
            { Debug.LogError("Hay spawning requires inventory, prefab and spawn points.", this); enabled = false; return; }
            Schedule();
        }

        void Schedule()
        {
            float minimum = Mathf.Max(.1f, spawnDelayRange.x);
            LastDelay = Random.Range(minimum, Mathf.Max(minimum, spawnDelayRange.y));
            nextSpawnTime = Time.time + LastDelay;
        }

        void Update()
        {
            for (int i = 0; i < spawnPoints.Length; i++)
                if (alive.TryGetValue(i, out var item) && (item == null || item.Depleted)) alive.Remove(i);
            if (Time.time < nextSpawnTime) return;
            var free = new List<int>();
            for (int i = 0; i < spawnPoints.Length; i++)
                if (spawnPoints[i] != null && !alive.ContainsKey(i)) free.Add(i);
            if (free.Count > 0)
            {
                int slot = free[Random.Range(0, free.Count)];
                var bundle = Instantiate(hayPrefab, spawnPoints[slot].position, Quaternion.Euler(0, Random.Range(0, 360), 0), transform);
                bundle.Initialize(resources);
                alive.Add(slot, bundle);
                LastSpawnTime = Time.time;
                SpawnCount++;
            }
            // Sample a new delay even when all slots are occupied; never queue a burst.
            Schedule();
        }
    }
}
