using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Zijian
{
    // Scene-specific progression. Existing workshops keep their behavior unless this is assigned.
    public sealed class FarmRecipeUnlocks : MonoBehaviour
    {
        [SerializeField] FarmResources farm;
        [SerializeField] Yunfan.PlayerResources crops;
        [SerializeField] GameObject unlockCardPrefab;
        readonly long[] collected = new long[4]; // milk, eggs, wool, carrots
        readonly bool[] queued = new bool[8];
        readonly bool[] unlocked = new bool[8];
        readonly Queue<int> pending = new();
        static readonly string[] Names = { "Cheese", "Butter", "Mayonnaise", "Yarn", "Meal", "Carrot Feed", "Carrot Mash", "Medicine" };
        static readonly string[] Recipes = { "2 Milk -> 1 Cheese", "1 Milk -> 1 Butter", "2 Eggs -> 1 Mayonnaise", "2 Wool -> 1 Yarn", "1 Milk + 1 Eggs -> 1 Meal", "1 Carrot -> 2 Feed", "2 Carrots + 1 Milk -> 5 Feed", "An animal was injured. Grab a free medicine dose and touch an animal to restore 20 HP." };
        bool started, showing;
        GameObject card;
        public string Announcement { get; private set; } = "";
        public bool IsUnlocked(int recipe) => recipe >= 0 && recipe < unlocked.Length && unlocked[recipe];
        public bool MedicineUnlocked => IsUnlocked(7);
        internal void BindCrops(Yunfan.PlayerResources inventory) => crops = inventory;

        void OnEnable()
        {
            if (farm != null) farm.Added += OnFarmAdded;
            if (farm != null) farm.AnimalDamaged += OnAnimalDamaged;
            if (crops != null) crops.Added += OnCropAdded;
            if (started) BeginReveals();
        }
        void Start()
        {
            if (farm == null || crops == null || unlockCardPrefab == null)
            { Debug.LogError("Recipe unlocks need both inventories and an announcement card prefab.", this); enabled = false; return; }
            for (int i = 0; i < 3; i++) collected[i] = Math.Max(collected[i], farm.Amount((FarmResource)(i + 2)));
            collected[3] = Math.Max(collected[3], crops.Get(Yunfan.ResourceType.Carrot));
            started = true; Evaluate();
        }
        void OnDisable()
        {
            if (farm != null) farm.Added -= OnFarmAdded;
            if (farm != null) farm.AnimalDamaged -= OnAnimalDamaged;
            if (crops != null) crops.Added -= OnCropAdded;
            StopAllCoroutines(); showing = false;
            if (card != null) Destroy(card);
            Announcement = "";
        }
        void OnFarmAdded(FarmResource resource, int amount)
        {
            if (resource < FarmResource.Milk || resource > FarmResource.Wool || amount <= 0) return;
            collected[(int)resource - 2] += amount;
            if (started) Evaluate();
        }
        void OnCropAdded(Yunfan.ResourceType resource, int amount)
        {
            if (resource != Yunfan.ResourceType.Carrot || amount <= 0) return;
            collected[3] += amount;
            if (started) Evaluate();
        }
        void OnAnimalDamaged()
        {
            QueueIf(7, true);
            if (started) BeginReveals();
        }
        void Evaluate()
        {
            // Acquisition totals never decrease when ingredients are spent or traded.
            QueueIf(0, collected[0] >= 2);
            QueueIf(1, collected[0] >= 1);
            QueueIf(2, collected[1] >= 2);
            QueueIf(3, collected[2] >= 2);
            QueueIf(4, collected[0] >= 1 && collected[1] >= 1);
            QueueIf(5, collected[3] >= 1);
            QueueIf(6, collected[3] >= 2 && collected[0] >= 1);
            BeginReveals();
        }
        void QueueIf(int recipe, bool reached)
        {
            if (!reached || queued[recipe]) return;
            queued[recipe] = true; pending.Enqueue(recipe);
        }
        void BeginReveals()
        {
            if (!showing && pending.Count > 0 && isActiveAndEnabled) StartCoroutine(RevealRecipes());
        }
        IEnumerator RevealRecipes()
        {
            showing = true;
            while (pending.Count > 0)
            {
                int recipe = pending.Peek();
                string title = recipe == 7 ? "Animal injured - Medicine unlocked!" : "New recipe unlocked: " + Names[recipe];
                Announcement = title + "\n" + Recipes[recipe];
                var view = Camera.main != null ? Camera.main.transform : transform;
                var forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
                if (forward.sqrMagnitude < .01f) forward = Vector3.forward;
                // Use Yunfan's card style, below his own announcements so both stay readable.
                card = Instantiate(unlockCardPrefab, view.position + forward * 1.6f + Vector3.down * .65f, Quaternion.LookRotation(forward));
                card.GetComponentInChildren<TMP_Text>().text = "<size=140%><color=#FFD84D><b>" + title + "</b></color></size>\n" + Recipes[recipe] + "\nAvailable at the farm workshop after this reveal.";
                yield return new WaitForSeconds(3f);
                unlocked[recipe] = true; pending.Dequeue();
                yield return new WaitForSeconds(2f);
                Destroy(card); card = null;
            }
            Announcement = ""; showing = false;
        }
    }
}
