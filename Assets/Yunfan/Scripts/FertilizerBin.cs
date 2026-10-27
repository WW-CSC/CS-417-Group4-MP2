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
            if (!PlayerResources.Instance.TrySpend(ResourceType.Fertilizer, 1))
            {
                bool marketOpen = Progression.Instance == null || Progression.Instance.MarketOpen;
                Hint.Show(transform, marketOpen
                    ? "No Fertilizer left\nTrade 2 Fiber for 1 Fertilizer at the Market"
                    : "No Fertilizer left\nHarvest 2 crops to open the Market, then trade Fiber for it", 1.2f);
                return;
            }
            Instantiate(pelletPrefab, spawnPoint.position, Quaternion.identity, transform.parent);
        }
    }
}