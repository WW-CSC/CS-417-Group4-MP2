using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;   // XRI 2.x. In XRI 3.x also add: using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Building Affordance: grab a miniature from the shelf, release it over the grid,
// and it becomes the full building snapped to a cell. A new miniature appears on the shelf.
[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable))]
public class Miniature : MonoBehaviour
{
    public GameObject fullPrefab;      // the real building
    public GameObject miniaturePrefab; // this same prefab, used to restock the shelf
    public string buildingId = "Furnace";
    public string foundationId = "";   // e.g. "Hearth" for the furnace; empty = none

    UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab;
    Vector3 shelfPos;
    Quaternion shelfRot;
    bool restocked;

    void Awake()
    {
        grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        shelfPos = transform.position;
        shelfRot = transform.rotation;
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    void OnGrabbed(SelectEnterEventArgs _)
    {
        if (restocked) return;
        restocked = true;
        Instantiate(miniaturePrefab, shelfPos, shelfRot);   // next one for next time
    }

    void OnReleased(SelectExitEventArgs _)
    {
        var built = GridManager.Instance.TryPlace(transform.position, fullPrefab, buildingId, foundationId);
        if (built != null) Destroy(gameObject);   // success: the mini is replaced by the real one
        // Failure (occupied, or missing foundation): the mini stays where dropped.
        // You could also teleport it back to shelfPos or flash it red as a signifier.
    }
}
