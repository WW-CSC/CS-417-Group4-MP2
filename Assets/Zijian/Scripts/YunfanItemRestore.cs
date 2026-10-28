using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Zijian
{
    public sealed class YunfanItemRestore : MonoBehaviour
    {
        [SerializeField] Transform cropFarm;
        readonly List<Home> homes = new();
        internal void BindCropFarm(Transform root) => cropFarm = root;
        public string LastMessage { get; private set; } = "Return available tools and seed bags to their starting positions.";

        sealed class Home
        {
            public XRGrabInteractable item;
            public Transform parent;
            public Vector3 position;
            public Quaternion rotation;
            public Rigidbody body;
        }

        void Awake()
        {
            if (cropFarm == null) { Debug.LogError("Item restore needs the crop farm root.", this); enabled = false; return; }
            // Include locked items now so their original pose is known after a later reveal.
            // Only reusable equipment is eligible: never recreate consumables or harvested resources.
            foreach (var item in cropFarm.GetComponentsInChildren<XRGrabInteractable>(true))
            {
                if (item.GetComponentInChildren<Yunfan.Tool>(true) == null &&
                    item.GetComponent<Yunfan.WateringCan>() == null &&
                    item.GetComponentInChildren<Yunfan.SeedBag>(true) == null) continue;
                homes.Add(new Home { item = item, parent = item.transform.parent,
                    position = item.transform.localPosition, rotation = item.transform.localRotation,
                    body = item.GetComponent<Rigidbody>() });
            }
        }

        public int Restore()
        {
            int restored = 0, held = 0;
            foreach (var home in homes)
            {
                // Never activate an item. This also respects the delay before unlock reveals.
                if (home.item == null || !home.item.gameObject.activeInHierarchy) continue;
                if (home.item.isSelected) { held++; continue; }
                var item = home.item.transform;
                item.SetParent(home.parent, false);
                item.SetLocalPositionAndRotation(home.position, home.rotation);
                if (home.body != null)
                {
                    home.body.position = item.position;
                    home.body.rotation = item.rotation;
                    if (!home.body.isKinematic)
                    {
                        home.body.linearVelocity = Vector3.zero;
                        home.body.angularVelocity = Vector3.zero;
                    }
                    home.body.Sleep();
                }
                restored++;
            }
            Physics.SyncTransforms();
            LastMessage = $"Returned {restored} available tools and seed bags."
                + (held > 0 ? $" Release {held} held item(s), then restore again." : " Locked items stay hidden.");
            return restored;
        }
    }
}
