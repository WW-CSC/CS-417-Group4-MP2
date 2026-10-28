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
    [TextArea] public string failHint = "Hunt boars to collect hides.";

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
            if (string.IsNullOrEmpty(c.name)) continue;
            if (pr.Get(c.name) < c.amount)
            {
                Flash($"Not enough {c.name}!\n{failHint}");
                return;
            }
        }

        foreach (ResourceAmount c in costs)
            if (!string.IsNullOrEmpty(c.name)) pr.Spend(c.name, c.amount);
        foreach (ResourceAmount r in rewards)
            if (!string.IsNullOrEmpty(r.name)) pr.Add(r.name, r.amount);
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
        yield return new WaitForSeconds(2.5f);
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
        if (list == null) return "";
        var sb = new StringBuilder();
        foreach (ResourceAmount r in list)
        {
            if (string.IsNullOrEmpty(r.name) || r.amount == 0) continue;
            if (sb.Length > 0) sb.Append(" + ");
            sb.Append($"{r.amount} {r.name}");
        }
        return sb.ToString();
    }

    [ContextMenu("Test: Buy")]
    void TestBuy() => Buy();
}