using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class FertilizerBin : MonoBehaviour
    {
        public GameObject pelletPrefab;
        public Transform spawnPoint;

        void Awake()
        {
            GetComponent<XRBaseInteractable>().selectEntered.AddListener(_ => Dispense());
        }

        void Dispense()
        {
            if (!PlayerResources.Instance.TrySpend(ResourceType.Fertilizer, 1)) return;
            Instantiate(pelletPrefab, spawnPoint.position, Quaternion.identity, transform.parent);
        }
    }
}