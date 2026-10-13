using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Yunfan
{
    public class FruitTree : MonoBehaviour
    {
        public float fruit = 0f;
        public float fruitPerSecond = 3f;
        public GameObject apple;

        bool picked;

        void Awake()
        {
            apple.GetComponent<XRBaseInteractable>().selectEntered.AddListener(_ => picked = true);
            apple.SetActive(false);
        }

        void Update()
        {
            if (picked)
            {
                picked = false;
                PlayerResources.Instance.Add(ResourceType.Apple, 1);
                fruit = 0f;
                apple.SetActive(false);
                return;
            }

            if (apple.activeSelf) return;

            fruit = Mathf.Min(100f, fruit + fruitPerSecond * Time.deltaTime);
            if (fruit >= 100f) apple.SetActive(true);
        }

        public void Water(float amount)
        {
            if (apple.activeSelf) return;
            fruit = Mathf.Min(100f, fruit + amount * 0.4f);
        }
    }
}