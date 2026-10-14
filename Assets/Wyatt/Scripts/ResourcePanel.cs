using System.Linq;
using System.Resources;
using TMPro;
using UnityEngine;

// Attach to a TextMeshPro text on a world-space canvas parented to the wrist.
public class ResourcePanel : MonoBehaviour
{
    public TMP_Text label;
    public string[] resourceNames = { "Iron Ore", "Coal", "Copper Ore", "Iron Ingot",
                                      "Copper Ingot", "Rubble", "Pickaxe", "Sword" };

    void Start()
    {
        ResourceManager.Instance.Changed += (_, __) => Refresh();
        Refresh();
    }

    void Refresh()
    {
        // Listing every resource, even at 0, keeps all of them visible in the video.
        label.text = string.Join("\n",
            resourceNames.Select(r => $"{r}: {ResourceManager.Instance.Get(r)}"));
    }
}
