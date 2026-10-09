using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public enum ToolType { Hoe, WateringCan, Sickle, Hammer, Axe }

    public interface IToolTarget
    {
        void OnToolHit(Tool tool);
    }

    public class Tool : MonoBehaviour
    {
        public ToolType type;
        public bool requireHeld = true;

        XRBaseInteractable interactable;

        void Awake()
        {
            interactable = GetComponentInParent<XRBaseInteractable>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (requireHeld && interactable != null && !interactable.isSelected) return;

            IToolTarget target = other.GetComponentInParent<IToolTarget>();
            if (target != null) target.OnToolHit(this);
        }
    }
}