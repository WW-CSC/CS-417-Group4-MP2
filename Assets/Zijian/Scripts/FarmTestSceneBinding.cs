using UnityEngine;
using Unity.XR.CoreUtils;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Zijian
{
    // Resolves host-scene references that Unity cannot store inside a prefab asset.
    [DefaultExecutionOrder(-200)]
    public sealed class FarmTestSceneBinding : MonoBehaviour
    {
        [SerializeField] FarmGridBuilder buildingYard;
        [Tooltip("Optional: assign the host XR Origin when its scene contains more than one rig.")]
        [SerializeField] XROrigin hostRig;
        public bool IsBound { get; private set; }

        void Awake()
        {
            Yunfan.PlayerResources crops = null;
            foreach (var inventory in FindObjectsByType<Yunfan.PlayerResources>())
                if (inventory.gameObject.scene == gameObject.scene)
                {
                    if (crops != null) { Debug.LogError("Farm found multiple crop inventories in the host scene.", this); return; }
                    crops = inventory;
                }
            if (crops != null)
            {
                foreach (var unlocks in GetComponentsInChildren<FarmRecipeUnlocks>(true)) unlocks.BindCrops(crops);
                foreach (var station in GetComponentsInChildren<YunfanCarrotFeedStation>(true)) station.BindCrops(crops);
                foreach (var restore in GetComponentsInChildren<YunfanItemRestore>(true)) restore.BindCropFarm(crops.transform.root);
            }
            if (hostRig == null)
            {
                foreach (var rig in FindObjectsByType<XROrigin>(FindObjectsSortMode.None))
                {
                    if (rig.gameObject.scene != gameObject.scene) continue;
                    if (hostRig != null)
                    {
                        Debug.LogWarning("Farm prefab found multiple XR Origins. Assign Host Rig in its Inspector before Play.", this);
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

        void Start()
        {
            // These adapters lived on the teammate tools in the test scene.
            // Wire the same interactions when the farms are combined as prefabs.
            foreach (var can in FindObjectsByType<Yunfan.WateringCan>())
            {
                if (can.gameObject.scene != gameObject.scene || can.GetComponentInChildren<YunfanCanAnimalContact>(true) != null) continue;
                var contact = new GameObject("AnimalWaterContact");
                contact.transform.SetParent(can.transform, false);
                var trigger = contact.AddComponent<SphereCollider>();
                trigger.isTrigger = true; trigger.radius = .3f; trigger.center = Vector3.up * .12f;
                contact.AddComponent<YunfanCanAnimalContact>();
            }
            foreach (var tool in FindObjectsByType<Yunfan.Tool>(FindObjectsInactive.Include))
                if (tool.gameObject.scene == gameObject.scene && tool.type == Yunfan.ToolType.Hoe && tool.GetComponent<YunfanHoeAnimalContact>() == null)
                    tool.gameObject.AddComponent<YunfanHoeAnimalContact>();
        }

        void Warn() => Debug.LogWarning("Farm prefab needs a host XR Origin with one Left and one Right Near-Far Interactor. Assign Host Rig and check the host UI Press trigger actions.", this);
    }
}
