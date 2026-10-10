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
            var types = (ResourceType[])Enum.GetValues(typeof(ResourceType));
            int rows = (types.Length + 1) / 2;
            var sb = new StringBuilder();
            for (int i = 0; i < rows; i++)
            {
                sb.Append(Line(types[i]));
                if (i + rows < types.Length)
                    sb.Append("<pos=55%>").Append(Line(types[i + rows]));
                sb.AppendLine();
            }
            text.text = sb.ToString();
        }

        string Line(ResourceType t)
        {
            return t + ": " + PlayerResources.Instance.Get(t);
        }
    }
}