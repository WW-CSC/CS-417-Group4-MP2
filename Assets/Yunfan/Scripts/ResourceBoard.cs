using System;
using System.Collections.Generic;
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
            if (Progression.Instance != null) Progression.Instance.UnlocksChanged += Refresh;
            Refresh();
        }

        void OnDestroy()
        {
            if (PlayerResources.Instance != null) PlayerResources.Instance.Changed -= Refresh;
            if (Progression.Instance != null) Progression.Instance.UnlocksChanged -= Refresh;
        }

        void Refresh()
        {
            var types = new List<ResourceType>();
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                if (Progression.Instance == null || Progression.Instance.IsUnlocked(t))
                    types.Add(t);

            int rows = (types.Count + 1) / 2;
            var sb = new StringBuilder();
            for (int i = 0; i < rows; i++)
            {
                sb.Append(Line(types[i]));
                if (i + rows < types.Count)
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