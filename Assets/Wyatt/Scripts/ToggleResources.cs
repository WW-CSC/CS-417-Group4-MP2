using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleResources : MonoBehaviour
{
    public GameObject canvas;
    public InputActionProperty toggle;
    void Start()
    {
        canvas.SetActive(false);
    }
    
    void OnEnable()
    {
        toggle.action.Enable();
        toggle.action.performed += ToggleCanvas;
    }

    void OnDisable()
    {
        toggle.action.performed -= ToggleCanvas;
        toggle.action.Disable();
    }

    void ToggleCanvas(InputAction.CallbackContext c)
    {
     
        canvas.SetActive(!canvas.activeSelf);
    }
}
