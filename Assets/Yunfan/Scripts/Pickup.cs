using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class Pickup : MonoBehaviour
    {
        public ResourceType type;
        public int amount = 1;

        void Awake()
        {
            GetComponent<XRBaseInteractable>().selectEntered.AddListener(_ => Collect());
        }

        void Collect()
        {
            PlayerResources.Instance.Add(type, amount);
            Destroy(gameObject);
        }
    }
}