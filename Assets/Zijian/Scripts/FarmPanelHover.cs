using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Zijian
{
    // Keep the card open while either controller moves from the animal to its UI.
    public sealed class FarmPanelHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        readonly HashSet<int> pointers = new HashSet<int>();
        public bool IsHovered => pointers.Count > 0;
        public void OnPointerEnter(PointerEventData data) => pointers.Add(data.pointerId);
        public void OnPointerExit(PointerEventData data) => pointers.Remove(data.pointerId);
        void OnDisable() => pointers.Clear();
    }
}
