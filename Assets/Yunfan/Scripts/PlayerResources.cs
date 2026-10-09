using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yunfan
{
    public enum ResourceType
    {
        WheatSeed, CarrotSeed, TomatoSeed,
        Wheat, Carrot, Tomato, Apple,
        Stone, Wood, Fiber, Fertilizer, Coin
    }

    public class PlayerResources : MonoBehaviour
    {
        public static PlayerResources Instance { get; private set; }

        public int startingSeeds = 3;
        public event Action Changed;

        readonly Dictionary<ResourceType, int> amounts = new();

        void Awake()
        {
            Instance = this;
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                amounts[t] = 0;
            amounts[ResourceType.WheatSeed] = startingSeeds;
            amounts[ResourceType.CarrotSeed] = startingSeeds;
            amounts[ResourceType.TomatoSeed] = startingSeeds;
        }

        public int Get(ResourceType type)
        {
            return amounts[type];
        }

        public void Add(ResourceType type, int amount)
        {
            amounts[type] += amount;
            Changed?.Invoke();
        }

        // Returns false and changes nothing if the player doesn't have enough.
        public bool TrySpend(ResourceType type, int amount)
        {
            if (amounts[type] < amount) return false;
            amounts[type] -= amount;
            Changed?.Invoke();
            return true;
        }
    }
}