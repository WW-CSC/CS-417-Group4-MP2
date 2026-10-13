using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    // Goes on the trigger tip of a seed bag. Touching a soil plot plants a crop.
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
            if (soil == null) return;
            if (!grid.WorldToCell(soil.transform.position, out Vector2Int cell)) return;
            if (!grid.IsEmpty(cell, GridLayer.Object)) return;
            if (!PlayerResources.Instance.TrySpend(seedType, 1)) return;

            grid.Place(cropPrefab, cell, GridLayer.Object);
        }
    }
}