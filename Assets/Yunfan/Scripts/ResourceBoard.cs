using System;
using System.Text;
using TMPro;
using UnityEngine;

namespace Yunfan
{
    public class ResourceBoard : MonoBehaviour
    {
        public TMP_Text text;

        void Start()
        {
            PlayerResources.Instance.Changed += Refresh;
            Refresh();
        }

        void OnDestroy()
        {
            if (PlayerResources.Instance != null)
                PlayerResources.Instance.Changed -= Refresh;
        }

        void Refresh()
        {
            var sb = new StringBuilder();
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                sb.AppendLine(t + ": " + PlayerResources.Instance.Get(t));
            text.text = sb.ToString();
        }
    }
}