using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;   


[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable))]
public class PressableButton : MonoBehaviour
{
    public UnityEvent onPressed;
    public bool triggerOnTouch = false;   
    public float cooldown = 0.4f;
    public Transform visual;            
    public float pressDepth = 0.01f;

    UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable;
    float nextAllowed;

    void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        interactable.selectEntered.AddListener(OnSelect);
        interactable.hoverEntered.AddListener(OnHover);
    }

    void OnDestroy()
    {
        if (interactable == null) return;
        interactable.selectEntered.RemoveListener(OnSelect);
        interactable.hoverEntered.RemoveListener(OnHover);
    }

    void OnSelect(SelectEnterEventArgs _) { if (!triggerOnTouch) Press(); }
    void OnHover(HoverEnterEventArgs _)   { if (triggerOnTouch) Press(); }

    public void Press()
    {
        if (Time.time < nextAllowed) return;
        nextAllowed = Time.time + cooldown;
        onPressed.Invoke();
        if (visual != null) StartCoroutine(Dip());
    }

    IEnumerator Dip()
    {
        var start = visual.localPosition;
        visual.localPosition = start - Vector3.up * pressDepth;
        yield return new WaitForSeconds(0.12f);
        visual.localPosition = start;
    }
}
