using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Zijian
{
    // Only the temporary integration prefab uses this host-scene adapter.
    [DefaultExecutionOrder(-200)]
    public sealed class FarmTestSceneBinding : MonoBehaviour
    {
        [SerializeField] FarmGridBuilder buildingYard;
        [Tooltip("Optional: assign the host XR Origin when its scene contains more than one rig.")]
        [SerializeField] XROrigin hostRig;
        public bool IsBound { get; private set; }

        void Awake()
        {
            if (hostRig == null)
            {
                foreach (var rig in FindObjectsByType<XROrigin>(FindObjectsSortMode.None))
                {
                    if (rig.gameObject.scene != gameObject.scene) continue;
                    if (hostRig != null)
                    {
                        Debug.LogWarning("Farm test prefab found multiple XR Origins. Assign Host Rig in its Inspector before Play.", this);
                        hostRig = null;
                        return;
                    }
                    hostRig = rig;
                }
            }
            NearFarInteractor left = null, right = null;
            if (hostRig != null)
                foreach (var controller in hostRig.GetComponentsInChildren<NearFarInteractor>(true))
                {
                    if (controller.handedness == InteractorHandedness.Left)
                    { if (left != null) { Warn(); return; } left = controller; }
                    if (controller.handedness == InteractorHandedness.Right)
                    { if (right != null) { Warn(); return; } right = controller; }
                }
            IsBound = buildingYard != null && buildingYard.BindControllers(left, right);
            if (!IsBound) Warn();
        }

        void Warn() => Debug.LogWarning("Farm test prefab needs a host XR Origin with one Left and one Right Near-Far Interactor. Assign Host Rig and check the host UI Press trigger actions.", this);
    }
}
