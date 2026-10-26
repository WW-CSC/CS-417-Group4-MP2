using System;
using UnityEngine;

namespace Zijian
{
    public enum FarmResource { Feed, Water, Milk, Eggs, Wool, Cheese, Butter, Mayonnaise, Yarn, Meal }

    public sealed class FarmResources : MonoBehaviour
    {
        public const int SupplyCapacity = 12;
        [SerializeField, Min(0)] int feed = SupplyCapacity;
        [SerializeField, Min(0)] int water = SupplyCapacity;
        [SerializeField, Min(0)] int milk;
        [SerializeField, Min(0)] int eggs;
        [SerializeField, Min(0)] int wool;
        [SerializeField, Min(0)] int cheese, butter, mayonnaise, yarn, meal;
        public event Action<FarmResource, int> Added;
        public event Action AnimalDamaged;
        internal void NotifyAnimalDamaged() => AnimalDamaged?.Invoke();

        public int Amount(FarmResource resource) => resource switch
        {
            FarmResource.Feed => feed,
            FarmResource.Water => water,
            FarmResource.Milk => milk,
            FarmResource.Eggs => eggs,
            FarmResource.Wool => wool,
            FarmResource.Cheese => cheese,
            FarmResource.Butter => butter,
            FarmResource.Mayonnaise => mayonnaise,
            FarmResource.Yarn => yarn,
            FarmResource.Meal => meal,
            _ => throw new ArgumentOutOfRangeException(nameof(resource))
        };

        public bool TrySpend(FarmResource resource, int amount)
        {
            if (amount <= 0 || Amount(resource) < amount) return false;
            Set(resource, Amount(resource) - amount);
            return true;
        }

        public void Add(FarmResource resource, int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Set(resource, checked(Amount(resource) + amount));
            Added?.Invoke(resource, amount);
        }

        public bool RefillSupply(FarmResource resource)
        {
            // The station provides care supplies; animal products must be earned.
            if (resource != FarmResource.Feed && resource != FarmResource.Water) return false;
            int missing = SupplyCapacity - Amount(resource);
            if (missing <= 0) return false;
            Add(resource, missing);
            return true;
        }

        void Set(FarmResource resource, int value)
        {
            switch (resource)
            {
                case FarmResource.Feed: feed = value; break;
                case FarmResource.Water: water = value; break;
                case FarmResource.Milk: milk = value; break;
                case FarmResource.Eggs: eggs = value; break;
                case FarmResource.Wool: wool = value; break;
                case FarmResource.Cheese: cheese = value; break;
                case FarmResource.Butter: butter = value; break;
                case FarmResource.Mayonnaise: mayonnaise = value; break;
                case FarmResource.Yarn: yarn = value; break;
                case FarmResource.Meal: meal = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(resource));
            }
        }

        public bool CanCraft(int recipe)
        {
            if (recipe < 0 || recipe >= 5 || Amount((FarmResource)(recipe + 5)) == int.MaxValue) return false;
            return recipe switch { 0 => milk >= 2, 1 => milk >= 1, 2 => eggs >= 2, 3 => wool >= 2, _ => milk >= 1 && eggs >= 1 };
        }

        public bool TryCraft(int recipe)
        {
            // Preflight every ingredient and output before changing anything.
            if (!CanCraft(recipe)) return false;
            switch (recipe)
            {
                case 0: milk -= 2; break;
                case 1: milk -= 1; break;
                case 2: eggs -= 2; break;
                case 3: wool -= 2; break;
                case 4: milk--; eggs--; break;
            }
            Add((FarmResource)(recipe + 5), 1);
            return true;
        }
    }
}
