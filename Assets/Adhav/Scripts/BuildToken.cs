using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class BuildToken : MonoBehaviour
{
    public GameObject buildingPrefab;
    public Collider ground;
    public string costResource = "Coins";
    public int cost = 20;
    public float cellSize = 2f;

    [Header("Error feedback")]
    public TMP_Text messageLabel;
    [TextArea] public string occupiedMessage = "A fence is already here.\nDrop it on an empty spot.";
    [TextArea] public string offGroundMessage = "Drop the mini fence over the grass to build.";

    Vector3 homePos;
    Quaternion homeRot;

    void Awake()
    {
        homePos = transform.position;
        homeRot = transform.rotation;
        GetComponent<XRGrabInteractable>().selectExited.AddListener(_ => OnReleased());
        if (messageLabel != null) messageLabel.text = "";
    }

    void OnReleased()
    {
        string error = TryBuild();
        transform.SetPositionAndRotation(homePos, homeRot);
        if (error != null) ShowMessage(error);
    }

    string TryBuild()
    {
        if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 10f)) return offGroundMessage;
        if (hit.collider != ground) return offGroundMessage;

        Vector3 p = hit.point;
        p.x = Mathf.Round(p.x / cellSize) * cellSize;
        p.z = Mathf.Round(p.z / cellSize) * cellSize;

        float yaw = Mathf.Round(transform.eulerAngles.y / 90f) * 90f;
        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);

        foreach (Collider c in Physics.OverlapBox(p + Vector3.up * 0.5f, Vector3.one * cellSize * 0.4f))
            if (c.GetComponentInParent<Fence>() != null) return occupiedMessage;

        PlayerResources pr = PlayerResources.Instance;
        if (pr == null || !pr.Spend(costResource, cost))
            return $"Need {cost} {costResource} to build.\nSell your loot at the counter first.";

        Instantiate(buildingPrefab, p, rot);
        return null;
    }

    void ShowMessage(string msg)
    {
        if (messageLabel == null) { Debug.Log(msg); return; }
        StopAllCoroutines();
        StartCoroutine(MessageRoutine(msg));
    }

    IEnumerator MessageRoutine(string msg)
    {
        messageLabel.text = msg;
        yield return new WaitForSeconds(2.5f);
        messageLabel.text = "";
    }
}