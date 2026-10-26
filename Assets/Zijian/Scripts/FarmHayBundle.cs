using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

namespace Zijian
{
    [RequireComponent(typeof(XRSimpleInteractable), typeof(BoxCollider))]
    public sealed class FarmHayBundle : MonoBehaviour
    {
        [SerializeField, Min(1)] int initialHay = 3;
        FarmResources resources;
        XRSimpleInteractable target;
        Text label;
        int lastHarvestFrame = -1;
        public int RemainingHay { get; private set; }
        public bool Depleted => RemainingHay <= 0;

        public void Initialize(FarmResources inventory)
        {
            resources = inventory;
            RemainingHay = Mathf.Max(1, initialHay);
            target = GetComponent<XRSimpleInteractable>();
            var go = new GameObject("HayStatus", typeof(RectTransform), typeof(Canvas));
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0, .85f, 0);
            go.transform.localScale = Vector3.one * .0025f;
            go.GetComponent<RectTransform>().sizeDelta = new Vector2(440, 120);
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            label = FarmWorldUI.Label(go.transform, "RemainingHay", "", 26, Vector2.zero, new Vector2(440, 120));
            label.alignment = TextAnchor.MiddleCenter;
            Refresh();
        }

        void Update()
        {
            if (resources == null || Depleted) return;
            foreach (var interactor in target.interactorsHovering)
            {
                XRInputButtonReader trigger = null;
                bool overUI = false;
                if (interactor is NearFarInteractor nearFar)
                { trigger = nearFar.uiPressInput; overUI = nearFar.TryGetCurrentUIRaycastResult(out _); }
                else if (interactor is XRRayInteractor ray)
                { trigger = ray.uiPressInput; overUI = ray.TryGetCurrentUIRaycastResult(out _); }
                if (!overUI && trigger != null && trigger.ReadWasPerformedThisFrame())
                { TryHarvest(); break; }
            }
        }

        public bool TryHarvest()
        {
            if (!isActiveAndEnabled || resources == null || Depleted || lastHarvestFrame == Time.frameCount || resources.Amount(FarmResource.Feed) == int.MaxValue) return false;
            lastHarvestFrame = Time.frameCount;
            resources.Add(FarmResource.Feed, 1);
            RemainingHay--;
            if (Depleted)
            {
                target.enabled = false;
                GetComponent<BoxCollider>().enabled = false;
                Destroy(gameObject);
            }
            else Refresh();
            return true;
        }

        void Refresh()
        {
            label.text = "RemainingHay " + RemainingHay + "/" + Mathf.Max(1, initialHay) + "\nPoint + trigger: collect 1 Feed";
            // Shrink the visible pile as its stock is harvested.
            var visual = transform.Find("HayVisual");
            if (visual != null) visual.localScale = new Vector3(1, .45f + .55f * RemainingHay / Mathf.Max(1, initialHay), 1);
        }

        void LateUpdate()
        {
            if (label != null && Camera.main != null)
                label.transform.parent.rotation = Quaternion.LookRotation(label.transform.parent.position - Camera.main.transform.position);
        }
    }
}
