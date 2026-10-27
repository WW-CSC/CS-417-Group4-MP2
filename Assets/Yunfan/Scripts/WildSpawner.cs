using System.Collections;
using UnityEngine;

namespace Yunfan
{
    public class WildSpawner : MonoBehaviour
    {
        public GameObject[] wildPrefabs;
        public int countEach = 4;
        public float keepClearRadius = 3f;

        public GameObject weedPrefab;
        public float weedSpawnInterval = 15f;
        public int maxWeeds = 12;
        public GameObject padPrefab;
        public Vector2Int[] padCells;

        GridManager grid;

        void Start()
        {
            grid = GetComponent<GridManager>();

            foreach (GameObject prefab in wildPrefabs)
                for (int i = 0; i < countEach; i++)
                    SpawnAtRandomCell(prefab, true);

            StartCoroutine(SpawnWeedsLoop());
        }

        IEnumerator SpawnWeedsLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(weedSpawnInterval - 5, weedSpawnInterval + 5));
                if (WeedCount() < maxWeeds) SpawnAtRandomCell(weedPrefab, false);
            }
        }

        int WeedCount()
        {
            return GetComponentsInChildren<Weed>().Length;
        }

        bool CanSpawn(Vector2Int cell)
        {
            return grid.IsEmpty(cell, GridLayer.Object) && grid.IsEmpty(cell, GridLayer.Ground);
        }

        void SpawnAtRandomCell(GameObject prefab, bool keepCenterClear)
        {
            var center = new Vector2((grid.width - 1) / 2f, (grid.height - 1) / 2f);

            for (int attempt = 0; attempt < 50; attempt++)
            {
                var cell = new Vector2Int(Random.Range(0, grid.width), Random.Range(0, grid.height));
                if (!CanSpawn(cell)) continue;
                if (keepCenterClear && Vector2.Distance(cell, center) < keepClearRadius) continue;

                Spawn(prefab, cell);
                return;
            }
        }

        void Spawn(GameObject prefab, Vector2Int cell)
        {
            GameObject go = grid.Place(prefab, cell, GridLayer.Object);
            if (go != null) go.transform.Rotate(0f, Random.Range(0, 4) * 90f, 0f);
        }

        public void SpreadWeed(Vector2Int from)
        {
            if (WeedCount() >= maxWeeds) return;

            int start = Random.Range(0, 4);
            for (int i = 0; i < 4; i++)
            {
                Vector2Int cell = from + GridManager.Directions[(start + i) % 4];
                if (!CanSpawn(cell)) continue;
                Spawn(weedPrefab, cell);
                return;
            }
        }

        public void PlacePads()
        {
            foreach (Vector2Int cell in padCells)
            {
                grid.Remove(cell, GridLayer.Object);
                grid.Remove(cell, GridLayer.Ground);
                grid.Place(padPrefab, cell, GridLayer.Ground);
            }
        }
    }
}