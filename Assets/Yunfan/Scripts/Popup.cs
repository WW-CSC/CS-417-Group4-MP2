using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class Popup : MonoBehaviour
    {
        public string id;
        public string message;
        public bool showOnGrab = false;
        public float height = 1f;

        static readonly HashSet<string> shown = new();
        const float AboveHint = 0.45f;

        TextMeshPro text;
        float timer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetShown()
        {
            shown.Clear();
        }

        void Start()
        {
            if (!showOnGrab) return;
            XRBaseInteractable interactable = GetComponentInParent<XRBaseInteractable>();
            if (interactable != null) interactable.selectEntered.AddListener(_ => TryShow());
        }

        void Update()
        {
            if (text != null)
            {
                Follow();
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    Destroy(text.gameObject);
                    text = null;
                }
                return;
            }

            if (showOnGrab || Camera.main == null || shown.Contains(id)) return;

            if (Vector3.Distance(Camera.main.transform.position, transform.position) < 2f)
                TryShow();
        }

        void TryShow()
        {
            if (shown.Contains(id) || Camera.main == null) return;
            shown.Add(id);

            text = new GameObject("Popup_" + id).AddComponent<TextMeshPro>();
            text.text = message.Replace("|", "\n");
            text.fontSize = 1.2f;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(2f, 0.8f);
            text.color = Color.white;
            text.outlineWidth = 0.25f;
            text.outlineColor = Color.black;

            timer = 10f;
            Follow();
        }

        void Follow()
        {
            Vector3 pos = transform.position + Vector3.up * height;

            foreach (Transform hint in Hint.Showing)
                if (hint != null && Vector3.Distance(hint.position, pos) < 1f)
                    pos = hint.position + Vector3.up * AboveHint;

            text.transform.position = pos;
            text.transform.rotation = Quaternion.LookRotation(
                text.transform.position - Camera.main.transform.position);
        }

        void OnDestroy()
        {
            if (text != null) Destroy(text.gameObject);
        }
    }
}