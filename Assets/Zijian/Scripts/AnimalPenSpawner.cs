using UnityEngine;

namespace Zijian
{
    public sealed class AnimalPenSpawner : MonoBehaviour
    {
        [SerializeField] FarmAnimal animalPrefab;
        [SerializeField] GameObject editModePreview;
        [SerializeField] FarmResources resources;
        [SerializeField] bool startAtFullHealth;
        [SerializeField] bool speciesNutrition;
        [SerializeField] Vector2 xRange = new Vector2(-.5f, .15f);
        [SerializeField] Vector2 zRange = new Vector2(.2f, .65f);
        public FarmAnimal Current { get; private set; }
        public FarmAnimal AnimalPrefab => animalPrefab;
        public Vector3 SpawnLocalPosition { get; private set; }

        void Awake()
        {
            if (editModePreview != null) editModePreview.SetActive(false);
        }

        void Start()
        {
            if (animalPrefab == null || resources == null)
            {
                Debug.LogError("Animal pen requires an animal prefab and player resources.", this);
                return;
            }
            SpawnLocalPosition = new Vector3(Random.Range(xRange.x, xRange.y), .026f, Random.Range(zRange.x, zRange.y));
            Current = Instantiate(animalPrefab, transform);
            Current.name = animalPrefab.name + " (Spawned)";
            Current.transform.localPosition = SpawnLocalPosition;
            Current.transform.localRotation = Quaternion.Euler(0, Random.Range(-12f, 12f), 0);
            Current.Initialize(resources, startAtFullHealth, speciesNutrition);
        }
    }
}
