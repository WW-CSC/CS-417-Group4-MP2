using UnityEngine;
using UnityEngine.UI;

namespace Zijian
{
    [DisallowMultipleComponent]
    public sealed class FarmAnimalStatusDisplay : MonoBehaviour
    {
        FarmAnimal animal;
        Collider animalCollider;
        Canvas carePanel;
        RectTransform display;
        readonly Image[] icons = new Image[4];
        Camera viewer;
        int lastMask = -1;

        public void Initialize(FarmAnimal owner, Canvas panel)
        {
            if (display != null) return;
            animal = owner;
            animalCollider = owner.GetComponent<Collider>();
            carePanel = panel;
            var ready = Resources.Load<Sprite>("Zijian/StatusIcons/" + animal.Product);
            var food = Resources.Load<Sprite>("Zijian/StatusIcons/Feed");
            var water = Resources.Load<Sprite>("Zijian/StatusIcons/Water");
            var health = Resources.Load<Sprite>("Zijian/StatusIcons/Health");
            var shineMaterial = Resources.Load<Material>("Zijian/StatusIcons/ReadyShine");
            if (ready == null || food == null || water == null || health == null || shineMaterial == null)
            {
                Debug.LogError("Animal status sprites or ready-product shine material are missing.", this);
                enabled = false;
                return;
            }

            var go = new GameObject("AnimalStatus", typeof(RectTransform), typeof(Canvas));
            display = go.GetComponent<RectTransform>();
            display.SetParent(transform, false);
            display.sizeDelta = new Vector2(440, 110);
            display.localScale = Vector3.one * .003f;
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            icons[0] = Icon("ReadyIcon", ready);
            icons[0].material = shineMaterial;
            icons[1] = Icon("FoodIcon", food);
            icons[2] = Icon("WaterIcon", water);
            icons[3] = Icon("HealthIcon", health);
            go.SetActive(false);
        }

        Image Icon(string name, Sprite sprite)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(display, false);
            rect.sizeDelta = new Vector2(92, 92);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        void LateUpdate()
        {
            if (display == null || animal == null) return;
            int mask = (animal.Ready ? 1 : 0) | (animal.Nutrition <= 0 ? 2 : 0) | (animal.Hydration <= 0 ? 4 : 0) | (animal.Health <= 30 ? 8 : 0);
            bool visible = mask != 0 && carePanel != null && !carePanel.gameObject.activeInHierarchy;
            display.gameObject.SetActive(visible);
            if (!visible) return;

            if (mask != lastMask)
            {
                int count = 0;
                for (int i = 0; i < icons.Length; i++) if ((mask & (1 << i)) != 0) count++;
                int slot = 0;
                for (int i = 0; i < icons.Length; i++)
                {
                    bool active = (mask & (1 << i)) != 0;
                    icons[i].gameObject.SetActive(active);
                    if (active) icons[i].rectTransform.anchoredPosition = new Vector2((slot++ - (count - 1) * .5f) * 105, 0);
                }
                lastMask = mask;
            }
            var bounds = animalCollider.bounds;
            Vector3 position = new Vector3(bounds.center.x, bounds.max.y + .25f, bounds.center.z);
            display.position = position;
            if (viewer == null) viewer = Camera.main;
            if (viewer != null)
            {
                Vector3 away = position - viewer.transform.position;
                if (away.sqrMagnitude > .01f) display.rotation = Quaternion.LookRotation(away, Vector3.up);
            }
        }

        void OnDisable()
        {
            if (display != null) display.gameObject.SetActive(false);
        }
    }
}
