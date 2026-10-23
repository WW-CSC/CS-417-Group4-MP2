using System.Collections.Generic;
using UnityEngine;

namespace Yunfan
{
    public class Achievements : MonoBehaviour
    {
        public static Achievements Instance { get; private set; }

        public GameObject[] trophies;

        const int GreenThumbGoal = 5;
        const int RockGoal = 2;

        static readonly string[] names =
            { "First Harvest", "Green Thumb", "Rock Breaker", "Engineer", "Full Basket" };

        static readonly string[] details =
        {
            "You harvested your first crop.",
            "You harvested 5 crops.",
            "You broke 2 boulders with the hammer.",
            "You built your first sprinkler.",
            "You harvested all 5 kinds of crops.",
        };

        readonly bool[] earned = new bool[5];
        readonly HashSet<ResourceType> cropKinds = new();
        int harvests;
        int boulders;

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            foreach (GameObject t in trophies) t.SetActive(false);
            PlayerResources.Instance.Added += OnAdded;
        }

        void OnDestroy()
        {
            if (PlayerResources.Instance != null) PlayerResources.Instance.Added -= OnAdded;
        }

        void OnAdded(ResourceType type, int amount)
        {
            if (type < ResourceType.Broccoli || type > ResourceType.Sunflower) return;

            harvests++;
            cropKinds.Add(type);

            Earn(0);
            if (harvests >= GreenThumbGoal) Earn(1);
            if (cropKinds.Count >= 5) Earn(4);
        }

        public void BoulderBroken()
        {
            boulders++;
            if (boulders >= RockGoal) Earn(2);
        }

        public void SprinklerBuilt()
        {
            Earn(3);
        }

        void Earn(int i)
        {
            if (earned[i]) return;
            earned[i] = true;
            trophies[i].SetActive(true);

            if (Progression.Instance != null)
                Progression.Instance.Announce("Achievement: " + names[i],
                    details[i] + " A trophy has been added to your shelf.");
        }
    }
}