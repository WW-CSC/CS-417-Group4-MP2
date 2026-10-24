using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Zijian
{
    // Attached only to the hoe head in the integration test scene.
    public sealed class YunfanHoeAnimalContact : MonoBehaviour
    {
        Yunfan.Tool tool;
        XRBaseInteractable grab;
        readonly Dictionary<Collider, FarmAnimal> contacts = new();
        readonly HashSet<FarmAnimal> hitAnimals = new();

        void Awake()
        {
            tool = GetComponent<Yunfan.Tool>();
            grab = GetComponentInParent<XRBaseInteractable>();
        }

        void OnTriggerEnter(Collider other) => Touch(other);
        void OnTriggerStay(Collider other) => Touch(other);
        void Touch(Collider other)
        {
            if (tool == null || tool.type != Yunfan.ToolType.Hoe || grab == null || !grab.isSelected) return;
            var animal = other.GetComponentInParent<FarmAnimal>();
            if (animal == null) return;
            contacts[other] = animal;
            if (!hitAnimals.Add(animal)) return;
            if (animal.TakeDamage(10f))
                Yunfan.Hint.Show(animal.transform, "Hoe hit: -10 HP\nUse medicine from the workshop to heal", .8f);
        }

        void OnTriggerExit(Collider other)
        {
            if (!contacts.TryGetValue(other, out var animal)) return;
            contacts.Remove(other);
            if (!contacts.ContainsValue(animal)) hitAnimals.Remove(animal);
        }
        void OnDisable() { contacts.Clear(); hitAnimals.Clear(); }
    }
}
