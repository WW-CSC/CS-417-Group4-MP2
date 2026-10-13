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

        XRBaseInteractable interactable;
        Collider head;

        void Awake()
        {
            interactable = GetComponentInParent<XRBaseInteractable>();
            head = GetComponent<Collider>();

            head.isTrigger = false;
            interactable.selectEntered.AddListener(_ => head.isTrigger = true);
            interactable.selectExited.AddListener(_ => head.isTrigger = false);
        }

        void OnTriggerEnter(Collider other)
        {
            IToolTarget target = other.GetComponentInParent<IToolTarget>();
            if (target != null) target.OnToolHit(this);
        }
    }
}