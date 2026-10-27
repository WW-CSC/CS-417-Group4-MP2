using TMPro;
using UnityEngine;

// Pop-up Tutorial: the first time the player's head comes near this object,
// a text bubble appears beside it. It hides when they walk away and doesn't come back.
// No tags or trigger colliders needed.
public class PopupTrigger : MonoBehaviour
{
    public GameObject popup;                         // a world-space Canvas with big TextMeshPro text
    public TMP_Text label;                           // optional: the text inside the popup
    [TextArea] public string message;                // optional: written into the label at start
    public float showDistance = 1.5f;
    public float hideDistance = 2.5f;
    public Vector3 popupOffset = new Vector3(0f, 0.4f, 0f);

    bool seen, showing;
    Transform cam;

    void Start()
    {
        popup.SetActive(false);
        if (label != null && !string.IsNullOrEmpty(message)) label.text = message;
    }

    void Update()
    {
        if (cam == null)
        {
            if (Camera.main == null) return;
            cam = Camera.main.transform;
        }

        float d = Vector3.Distance(cam.position, transform.position);

        if (!seen && d < showDistance)
        {
            seen = true;
            showing = true;
            popup.SetActive(true);
        }
        else if (showing && d > hideDistance)
        {
            showing = false;
            popup.SetActive(false);
        }

        if (showing)
        {
            popup.transform.position = transform.position + popupOffset;
            // Billboard: face the headset so the text is readable.
            popup.transform.rotation = Quaternion.LookRotation(popup.transform.position - cam.position);
        }
    }
}
