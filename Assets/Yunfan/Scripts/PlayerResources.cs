using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yunfan
{
    public enum ResourceType
    {
        BroccoliSeed, CarrotSeed, CauliflowerSeed, CornSeed, SunflowerSeed,
        Broccoli, Carrot, Cauliflower, Corn, Sunflower,
        Apple, Stone, Wood, Fiber, Fertilizer, Coin
    }

    public class PlayerResources : MonoBehaviour
    {
        public static PlayerResources Instance { get; private set; }

        public int startingSeeds = 3;
        public event Action Changed;
        public event Action<ResourceType, int> Added;

        readonly Dictionary<ResourceType, int> amounts = new();

        void Awake()
        {
            Instance = this;
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                amounts[t] = t.ToString().EndsWith("Seed") ? startingSeeds : 0;
            amounts[ResourceType.Fertilizer] = 2;
            amounts[ResourceType.CarrotSeed] = 5;
        }

        public int Get(ResourceType type)
        {
            return amounts[type];
        }

        public void Add(ResourceType type, int amount)
        {
            amounts[type] += amount;
            Changed?.Invoke();
            Added?.Invoke(type, amount);
        }

        public bool TrySpend(ResourceType type, int amount)
        {
            if (amounts[type] < amount) return false;
            amounts[type] -= amount;
            Changed?.Invoke();
            return true;
        }
    }
}