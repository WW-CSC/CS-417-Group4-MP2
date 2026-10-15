using System.Collections;
using System.Text;
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[System.Serializable]
public struct ResourceAmount
{
    public string name;
    public int amount;
}

[RequireComponent(typeof(XRSimpleInteractable))]
public class ShopButton : MonoBehaviour
{
    public string recipeName = "Sell Hide";
    public ResourceAmount[] costs;
    public ResourceAmount[] rewards;
    public GameObject spawnPrefab;
    public Transform spawnPoint;
    public TMP_Text label;

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => Buy());
        ShowLabel(null);
    }

    public void Buy()
    {
        PlayerResources pr = PlayerResources.Instance;
        if (pr == null) return;

        foreach (ResourceAmount c in costs)
        {
            if (pr.Get(c.name) < c.amount) { Flash("Not enough " + c.name); return; }
        }

        foreach (ResourceAmount c in costs) pr.Spend(c.name, c.amount);
        foreach (ResourceAmount r in rewards) pr.Add(r.name, r.amount);
        if (spawnPrefab != null && spawnPoint != null)
            Instantiate(spawnPrefab, spawnPoint.position, spawnPoint.rotation);

        Flash("Done!");
    }

    void Flash(string msg)
    {
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(msg));
    }

    IEnumerator FlashRoutine(string msg)
    {
        ShowLabel(msg);
        yield return new WaitForSeconds(1.5f);
        ShowLabel(null);
    }

    void ShowLabel(string extra)
    {
        if (label == null) return;
        string gets = Describe(rewards);
        if (spawnPrefab != null) gets += (gets.Length > 0 ? " + " : "") + spawnPrefab.name;
        label.text = $"{recipeName}\n{Describe(costs)} -> {gets}" + (extra != null ? $"\n<b>{extra}</b>" : "");
    }

    static string Describe(ResourceAmount[] list)
    {
        if (list == null || list.Length == 0) return "";
        var sb = new StringBuilder();
        for (int i = 0; i < list.Length; i++)
        {
            if (i > 0) sb.Append(" + ");
            sb.Append($"{list[i].amount} {list[i].name}");
        }
        return sb.ToString();
    }

    [ContextMenu("Test: Buy")]
    void TestBuy() => Buy();
}