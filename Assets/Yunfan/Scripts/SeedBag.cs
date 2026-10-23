using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class SeedBag : MonoBehaviour
    {
        public ResourceType seedType;
        public GameObject cropPrefab;

        GridManager grid;
        XRBaseInteractable interactable;

        void Awake()
        {
            grid = GetComponentInParent<GridManager>();
            interactable = GetComponentInParent<XRBaseInteractable>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (interactable != null && !interactable.isSelected) return;

            SoilPlot soil = other.GetComponentInParent<SoilPlot>();
            if (soil == null)
            {
                if (other.GetComponentInParent<TillableGround>() != null
                    && grid.WorldToCell(transform.position, out Vector2Int bare)
                    && grid.Get(bare, GridLayer.Ground) == null)
                    Hint.Show(transform, "No soil here\nTill the ground with the hoe first", 0.3f);
                return;
            }

            if (!grid.WorldToCell(soil.transform.position, out Vector2Int cell)) return;

            if (!grid.IsEmpty(cell, GridLayer.Object))
            {
                Hint.Show(soil.transform, "This plot already has a crop\nHarvest it first, or till a new plot");
                return;
            }

            if (!PlayerResources.Instance.TrySpend(seedType, 1))
            {
                if (Progression.Instance != null && !Progression.Instance.MarketOpen)
                {
                    PlayerResources.Instance.Add(seedType, 2);
                    Hint.Show(transform, "Out of seeds before the Market opens\nHere are 2 more, keep the soil wet so they grow", 0.3f);
                }
                else Hint.Show(transform, $"No {seedType} left\nBuy more seeds at the Market", 0.3f);
                return;
            }

            grid.Place(cropPrefab, cell, GridLayer.Object);
        }
    }
}