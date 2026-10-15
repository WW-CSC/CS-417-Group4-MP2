using System.Text;
using TMPro;
using UnityEngine;

public class ResourcePanel : MonoBehaviour
{
    public TMP_Text label;
    public int columns = 2;
   public string[] resourceNames = { "Iron Ore", "Coal", "Copper Ore", "Gold Ore", "Zinc Ore", "Tin Ore", "Tin Ingots", "Zinc Ingots", "Gold Ingots", "Brass Ingots", "Gold Coins", "Iron Ingots",
                                      "Copper Ingots", "Brass Ingots", "Rubble", "Pickaxe", "Sword" };

    void Start()
    {
        ResourceManager.Instance.Changed += (_, __) => Refresh();
        Refresh();
    }

    void Refresh()
    {
        var sb = new StringBuilder();

        for (int i = 0; i < resourceNames.Length; i++)
        {
            int col = i % columns;

            if (col == 0 && i > 0) sb.Append('\n');                       
            if (col > 0) sb.Append($"<pos={col * 100 / columns}%>"); 

            sb.Append($"{resourceNames[i]}: {ResourceManager.Instance.Get(resourceNames[i])}");
        }

        label.text = sb.ToString();
    }
}
