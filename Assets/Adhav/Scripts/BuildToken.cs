using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class BuildToken : MonoBehaviour
{
    public GameObject buildingPrefab;
    public Collider ground;           
    public string costResource = "Coins";
    public int cost = 20;
    public float cellSize = 2f;
    Vector3 homePos;
    Quaternion homeRot;

    void Awake()
    {
        homePos = transform.position;
        homeRot = transform.rotation;
        GetComponent<XRGrabInteractable>().selectExited.AddListener(_ => OnReleased());
    }

    void OnReleased()
    {
        TryBuild();
        transform.SetPositionAndRotation(homePos, homeRot);
    }

    void TryBuild()
    {
        if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 10f)) return;
        if (hit.collider != ground) return;

        Vector3 p = hit.point;
        p.x = Mathf.Round(p.x / cellSize) * cellSize;
        p.z = Mathf.Round(p.z / cellSize) * cellSize;

        float yaw = Mathf.Round(transform.eulerAngles.y / 90f) * 90f;
        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);

        foreach (Collider c in Physics.OverlapBox(p + Vector3.up * 0.5f, Vector3.one * cellSize * 0.4f))
            if (c.GetComponentInParent<Fence>() != null) return;

        PlayerResources pr = PlayerResources.Instance;
        if (pr == null || !pr.Spend(costResource, cost))
        {
            Debug.Log($"Not enough {costResource} to build");
            return;
        }

        Instantiate(buildingPrefab, p, rot);
    }
}