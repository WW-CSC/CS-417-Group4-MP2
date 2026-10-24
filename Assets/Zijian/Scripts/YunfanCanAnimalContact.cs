using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Zijian
{
    // Added only to the test scene's can; Yunfan's prefab retains its crop-watering behavior.
    public sealed class YunfanCanAnimalContact : MonoBehaviour
    {
        Yunfan.WateringCan can;
        XRBaseInteractable grab;
        readonly Dictionary<Collider, FarmAnimal> contacts = new();
        readonly HashSet<FarmAnimal> served = new();

        void Awake()
        {
            can = GetComponentInParent<Yunfan.WateringCan>();
            grab = GetComponentInParent<XRBaseInteractable>();
        }

        void OnTriggerEnter(Collider other) => Touch(other);
        void OnTriggerStay(Collider other) => Touch(other);
        void Touch(Collider other)
        {
            var animal = other.GetComponentInParent<FarmAnimal>();
            if (animal == null) return;
            contacts[other] = animal;
            if (can == null || grab == null || !grab.isSelected || served.Contains(animal)) return;
            served.Add(animal);
            TryWater(animal);
        }

        public bool TryWater(FarmAnimal animal)
        {
            if (can == null || animal == null) return false;
            if (can.waterLevel < 20f)
            {
                Yunfan.Hint.Show(can.transform, "Need 20% water\nTouch the ranch barrel or dip in the canal", .5f);
                return false;
            }
            float hydration = animal.Kind switch
            {
                AnimalKind.Cow => 25f,
                AnimalKind.Chicken => 45f,
                _ => 35f
            };
            if (!animal.ReceiveWater(hydration))
            {
                Yunfan.Hint.Show(animal.transform, "Animal cannot drink right now\nIf already full, try another animal", .8f);
                return false;
            }
            can.waterLevel -= 20f;
            Yunfan.Hint.Show(animal.transform, $"{animal.Kind}: +{hydration} Hydration\nWatering can -20%", .8f);
            return true;
        }

        void OnTriggerExit(Collider other)
        {
            if (!contacts.TryGetValue(other, out var animal)) return;
            contacts.Remove(other);
            if (!contacts.ContainsValue(animal)) served.Remove(animal);
        }
        void OnDisable() { contacts.Clear(); served.Clear(); }
    }
}
