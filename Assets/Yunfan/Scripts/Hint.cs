using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Yunfan
{
    public class Hint : MonoBehaviour
    {
        const float Duration = 2.5f;
        const float Cooldown = 2f;
        const float SandboxDuration = 6f;

        static readonly Dictionary<string, float> lastShown = new();
        static readonly Dictionary<Transform, Hint> active = new();
        public static readonly List<Transform> Showing = new();

        Transform anchor;
        float height;
        TextMeshPro text;
        float timer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetState()
        {
            lastShown.Clear();
            active.Clear();
            Showing.Clear();
        }

        public static void Show(Transform anchor, string message, float height = 0.5f)
        {
            if (anchor == null) return;
            if (lastShown.TryGetValue(message, out float last) && Time.time - last < Cooldown) return;
            lastShown[message] = Time.time;

            if (!active.TryGetValue(anchor, out Hint hint) || hint == null)
            {
                hint = new GameObject("Hint").AddComponent<Hint>();
                hint.Build();
                active[anchor] = hint;
                Showing.Add(hint.transform);
            }

            hint.anchor = anchor;
            hint.height = height;
            hint.text.text = message;
            hint.timer = Duration;
            hint.Follow();
        }

        public static void ShowAt(Vector3 position, string message)
        {
            Transform anchor = new GameObject("HintAnchor").transform;
            anchor.position = position;
            Destroy(anchor.gameObject, SandboxDuration);

            Show(anchor, message, 0f);
            if (active.TryGetValue(anchor, out Hint hint)) hint.timer = SandboxDuration;
        }

        void Build()
        {
            text = gameObject.AddComponent<TextMeshPro>();
            text.fontSize = 0.8f;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(2f, 0.6f);
            text.color = new Color(1f, 0.85f, 0.3f);
            text.outlineWidth = 0.25f;
            text.outlineColor = Color.black;
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f || anchor == null)
            {
                Destroy(gameObject);
                return;
            }
            Follow();
            text.alpha = Mathf.Clamp01(timer / 0.5f);
        }

        void Follow()
        {
            transform.position = anchor.position + Vector3.up * height;
            if (Camera.main != null)
                transform.rotation = Quaternion.LookRotation(
                    transform.position - Camera.main.transform.position);
        }

        void OnDestroy()
        {
            Showing.Remove(transform);
            if (active.TryGetValue(anchor, out Hint h) && h == this) active.Remove(anchor);
        }
    }
}