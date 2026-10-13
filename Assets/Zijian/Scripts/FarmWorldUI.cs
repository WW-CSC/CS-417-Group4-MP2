using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace Zijian
{
    public static class FarmWorldUI
    {
        public static Canvas Board(Transform parent, string name, Vector2 size, float scale)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(TrackedDeviceGraphicRaycaster));
            go.transform.SetParent(parent, false); go.GetComponent<RectTransform>().sizeDelta = size; go.transform.localScale = Vector3.one * scale;
            var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace; canvas.worldCamera = Camera.main;
            go.AddComponent<Image>().color = new Color(.96f,.95f,.89f);
            go.GetComponent<TrackedDeviceGraphicRaycaster>().checkFor3DOcclusion = true;
            go.GetComponent<GraphicRaycaster>().blockingObjects = GraphicRaycaster.BlockingObjects.ThreeD;
            return canvas;
        }
        static RectTransform Rect(Transform parent,string name,Vector2 min,Vector2 max)
        {
            var go = new GameObject(name,typeof(RectTransform)); var rect = go.GetComponent<RectTransform>(); rect.SetParent(parent,false);
            rect.anchorMin = rect.anchorMax = Vector2.zero; rect.offsetMin = min; rect.offsetMax = max; return rect;
        }
        public static Text Label(Transform parent,string name,string value,int size,Vector2 min,Vector2 max)
        {
            var text = Rect(parent,name,min,max).gameObject.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.text = value;
            text.fontSize = size; text.alignment = TextAnchor.MiddleLeft; text.color = new Color(.14f,.21f,.20f); text.raycastTarget = false; return text;
        }
        public static Button Button(Transform parent,string name,string caption,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
        {
            var rect = Rect(parent,name,min,max); var image = rect.gameObject.AddComponent<Image>(); image.color = new Color(.25f,.43f,.30f);
            var button = rect.gameObject.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            var text = Label(rect,"Caption",caption,22,Vector2.zero,max-min); text.alignment = TextAnchor.MiddleCenter; text.color = Color.white;
            return button;
        }
    }
}
