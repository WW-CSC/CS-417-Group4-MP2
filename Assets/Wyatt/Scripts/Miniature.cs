using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;   // XRI 2.x. In XRI 3.x also add: using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Building Affordance: grab a miniature from the shelf and let go over the grid.
// A coloured tile shows the target cell while you hold it (green = OK, red = can't build).
// On success the mini becomes the full building and a new mini appears on the shelf.
[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
public class Miniature : MonoBehaviour
{
    public GameObject fullPrefab;       // the real building
    public GameObject miniaturePrefab;  // this same miniature prefab, used to restock the shelf
    public string buildingId = "Furnace";
    public string foundationId = "";    // e.g. "Hearth" for the furnace; empty = none

    [Header("Optional cost")]
    public string costResource = "";    // e.g. "Iron Ingot"; empty = free
    public int costAmount = 0;

    public bool returnToShelfOnFail = true;

    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;
    Vector3 shelfPos;
    Quaternion shelfRot;
    GameObject ghost;
    Renderer ghostRenderer;

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        shelfPos = transform.position;
        shelfRot = transform.rotation;
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    void OnDestroy() => DestroyGhost();

    bool CanAfford =>
        string.IsNullOrEmpty(costResource) || ResourceManager.Instance.Get(costResource) >= costAmount;

    void OnGrabbed(SelectEnterEventArgs _)
    {
        var g = GridManager.Instance;
        ghost = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(ghost.GetComponent<Collider>());
        ghost.transform.localScale = new Vector3(g.cellSize * 0.95f, 0.02f, g.cellSize * 0.95f);
        ghostRenderer = ghost.GetComponent<Renderer>();
    }

    void Update()
    {
        if (ghost == null) return;

        var g = GridManager.Instance;
        var cell = g.WorldToCell(transform.position);
        bool ok = g.CanPlace(cell, buildingId, foundationId) && CanAfford;

        ghost.transform.position = g.CellToWorld(cell, g.BaseY(cell, foundationId) + 0.01f);
        ghostRenderer.material.color = ok ? new Color(0.2f, 0.9f, 0.3f) : new Color(0.9f, 0.2f, 0.2f);
    }

    void OnReleased(SelectExitEventArgs _)
    {
        DestroyGhost();

        GameObject built = null;
        if (CanAfford)
            built = GridManager.Instance.TryPlace(transform.position, fullPrefab, buildingId, foundationId);

        if (built != null)
        {
            ThresholdManager.Count("Built " + buildingId);
            if (!string.IsNullOrEmpty(costResource))
                ResourceManager.Instance.TryConsume(costResource, costAmount);

            Instantiate(miniaturePrefab, shelfPos, shelfRot);   // restock the shelf
            Destroy(gameObject);
        }
        else if (returnToShelfOnFail)
        {
            ReturnToShelf();
        }
    }

    void ReturnToShelf()
    {
        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
#else
            rb.velocity = Vector3.zero;
#endif
            rb.angularVelocity = Vector3.zero;
        }
        transform.SetPositionAndRotation(shelfPos, shelfRot);
    }

    void DestroyGhost()
    {
        if (ghost != null) Destroy(ghost);
        ghost = null;
    }
}
