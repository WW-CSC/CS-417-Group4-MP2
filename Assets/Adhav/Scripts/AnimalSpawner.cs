using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    public Animal[] animalPrefabs;
    public Goal goal;

    [Header("Spawn ring around the goal")]
    public float minRadius = 12f;
    public float maxRadius = 20f;

    [Header("Wild: spawned at game start")]
    public int startCount = 5;

    [Header("Intermittent: spawned during the game")]
    public float minDelay = 3f;
    public float maxDelay = 8f;
    public int maxAlive = 15;

    readonly List<Animal> alive = new List<Animal>();

    void Start()
    {
        for (int i = 0; i < startCount; i++) Spawn();
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (goal != null && !goal.IsDestroyed)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
            alive.RemoveAll(a => a == null);
            if (alive.Count < maxAlive) Spawn();
        }
    }

    void Spawn()
    {
        if (animalPrefabs.Length == 0 || goal == null) return;

        float angle = Random.Range(0f, Mathf.PI * 2f);
        float dist = Random.Range(minRadius, maxRadius);
        Vector3 pos = goal.transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;
        pos.y = transform.position.y;

        Animal prefab = animalPrefabs[Random.Range(0, animalPrefabs.Length)];
        Animal animal = Instantiate(prefab, pos, Quaternion.identity);
        animal.goal = goal;
        alive.Add(animal);
    }
}
