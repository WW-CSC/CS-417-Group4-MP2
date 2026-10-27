using UnityEngine;

namespace Zijian
{
    public enum AnimalKind { Cow, Chicken, Sheep }

    public sealed class FarmAnimal : MonoBehaviour
    {
        [SerializeField] AnimalKind kind;
        [SerializeField, Range(0, 100)] float nutrition = 70;
        [SerializeField, Range(0, 100)] float hydration = 75;
        [SerializeField, Range(0, 100)] float production;
        [SerializeField, Range(0, 100)] float health = 70;
        [SerializeField, Min(0)] float nutritionLossPerSecond = .9f;
        [SerializeField, Min(0)] float hydrationLossPerSecond = 1.1f;
        [SerializeField, Min(0)] float productionPerSecond = 5;
        FarmResources resources;
        bool useSpeciesNutrition;

        public float FeedPelletNutrition => useSpeciesNutrition ? SpeciesNutrition : 25;
        float SpeciesNutrition => kind switch
        {
            AnimalKind.Cow => 25,
            AnimalKind.Chicken => 45,
            _ => 35
        };

        public AnimalKind Kind => kind;
        public float Nutrition => nutrition;
        public float Hydration => hydration;
        public float Production => production;
        public float Health => health;
        public bool Ready => health > 0 && production >= 100;
        public float ProductionMultiplier => health <= 0 ? 0 : nutrition <= 0 || hydration <= 0 ? .5f : 1;
        public bool CanFeed => resources != null && nutrition < 99.99f && resources.Amount(FarmResource.Feed) > 0;
        public bool CanWater => resources != null && hydration < 99.99f && resources.Amount(FarmResource.Water) > 0;
        public bool CanCollect => resources != null && Ready;
        public string LastAction { get; private set; } = "Keep me fed and watered.";
        public FarmResource Product => kind switch
        {
            AnimalKind.Cow => FarmResource.Milk,
            AnimalKind.Chicken => FarmResource.Eggs,
            _ => FarmResource.Wool
        };
        public string ProductionStat => kind switch
        {
            AnimalKind.Cow => "MilkReadiness",
            AnimalKind.Chicken => "EggReadiness",
            _ => "WoolGrowth"
        };

        public void Initialize(FarmResources owner, bool startAtFullHealth = false, bool speciesNutrition = false)
        {
            resources = owner;
            useSpeciesNutrition = speciesNutrition;
            if (startAtFullHealth) health = 100;
        }

        void Update()
        {
            // Preview animals remain uninitialized. Only the spawned instances simulate.
            if (resources != null) Advance(Time.deltaTime);
        }

        public void Advance(float seconds)
        {
            if (seconds <= 0 || float.IsNaN(seconds) || float.IsInfinity(seconds)) return;
            // Explicit Euler integration: next value = current value + rate * elapsed seconds.
            // Split at need depletion: full production beforehand, half afterward.
            float suppliedSeconds = nutrition > 0 && hydration > 0 ? seconds : 0;
            if (nutritionLossPerSecond > 0) suppliedSeconds = Mathf.Min(suppliedSeconds, nutrition / nutritionLossPerSecond);
            if (hydrationLossPerSecond > 0) suppliedSeconds = Mathf.Min(suppliedSeconds, hydration / hydrationLossPerSecond);
            nutrition = Mathf.Clamp(nutrition - nutritionLossPerSecond * seconds, 0, 100);
            hydration = Mathf.Clamp(hydration - hydrationLossPerSecond * seconds, 0, 100);
            float deprivedSeconds = seconds - suppliedSeconds;
            // Hunger and thirst affect production only. External hazards own damage timing.
            if (health <= 0)
            {
                production = 0;
                return;
            }
            production = Mathf.Clamp(production + productionPerSecond * (suppliedSeconds + deprivedSeconds * .5f), 0, 100);
        }

        /// <summary>Called by a pest's collision/trigger handler after its attack cooldown.</summary>
        public bool TakeDamage(float amount)
        {
            // Ignore preview animals and invalid damage; keep Health owned by this component.
            if (resources == null || !isActiveAndEnabled || health <= 0 || amount <= 0 || float.IsNaN(amount) || float.IsInfinity(amount)) return false;
            float previousHealth = health;
            health = Mathf.Max(0, health - amount);
            if (health <= 0) production = 0;
            LastAction = health <= 0 ? "Injured: production stopped. Use medicine to recover." : "Animal injured: use medicine to restore health.";
            if (health < previousHealth) resources.NotifyAnimalDamaged();
            return true;
        }

        public bool Feed()
        {
            if (!CanFeed || !resources.TrySpend(FarmResource.Feed, 1)) return false;
            float amount = useSpeciesNutrition ? SpeciesNutrition : 30;
            float gained = Mathf.Min(amount, 100 - nutrition);
            nutrition = Mathf.Min(100, nutrition + amount);
            LastAction = $"Fed: nutrition +{gained:0.#}, feed -1.";
            return true;
        }

        public bool GiveWater()
        {
            if (!CanWater || !resources.TrySpend(FarmResource.Water, 1)) return false;
            hydration = Mathf.Min(100, hydration + 35);
            LastAction = "Watered: hydration +35, water -1.";
            return true;
        }

        /// <summary>Accept water supplied by an external container, without spending farm inventory.</summary>
        public bool ReceiveWater(float amount)
        {
            if (resources == null || !isActiveAndEnabled || amount <= 0 || float.IsNaN(amount) || float.IsInfinity(amount) || hydration >= 99.99f) return false;
            hydration = Mathf.Min(100, hydration + amount);
            LastAction = "Watering can received: hydration increased.";
            return true;
        }

        public bool Collect()
        {
            if (!CanCollect) return false;
            resources.Add(Product, 1);
            production = 0;
            LastAction = Product + " +1. Production starts again.";
            return true;
        }

        public bool ReceiveFeed(float amount)
        {
            if (resources == null || amount <= 0 || float.IsNaN(amount) || float.IsInfinity(amount) || nutrition >= 100) return false;
            float gained = Mathf.Min(amount, 100 - nutrition);
            nutrition = Mathf.Min(100, nutrition + amount);
            LastAction = $"Feed pellet received: nutrition +{gained:0.#}.";
            return true;
        }
        public bool ReceiveMedicine(float amount)
        {
            if (resources == null || amount <= 0 || float.IsNaN(amount) || float.IsInfinity(amount) || health >= 100) return false;
            if (health <= 0) production = 0;
            health = Mathf.Min(100, health + amount);
            LastAction = "Medicine received: health increased.";
            return true;
        }
    }
}
