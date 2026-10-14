using UnityEngine;

// Pop-up Tutorial: shows text next to a mechanic the first time the player's hand/head gets near.
// Needs a trigger Collider on this object; give your hand colliders the tag "PlayerHand".
public class PopupTrigger : MonoBehaviour
{
    public GameObject popup;   // world-space canvas with large TextMeshPro text
    bool seen;

    void Start() => popup.SetActive(false);

    void OnTriggerEnter(Collider other)
    {
        if (seen || !other.CompareTag("PlayerHand")) return;
        seen = true;
        popup.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (seen && other.CompareTag("PlayerHand")) popup.SetActive(false);
    }

    void LateUpdate()
    {
        if (!popup.activeSelf) return;
        // Billboard: face the headset, text readable in VR.
        var cam = Camera.main.transform;
        popup.transform.rotation = Quaternion.LookRotation(popup.transform.position - cam.position);
    }
}
