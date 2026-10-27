using System.Collections;
using UnityEngine;
using TMPro;

[System.Serializable]
public class Threshold
{
    public string resource = "Boar Hide";
    public int amount = 3;
    public string goalText = "Hunt 3 boars";
    public string revealTitle = "Trading Post";
    [TextArea] public string revealText = "Sell your hides here for coins!";
    public GameObject[] unlocks;
}

public class ProgressionManager : MonoBehaviour
{
    public Threshold[] thresholds;
    public TMP_Text goalLabel;
    public TMP_Text revealLabel;
    public float revealSeconds = 4f;

    int current;
    bool revealing;

    void Awake()
    {
        foreach (Threshold t in thresholds)
            foreach (GameObject g in t.unlocks)
                if (g != null) g.SetActive(false);

        if (goalLabel != null) goalLabel.text = "";
        if (revealLabel != null) revealLabel.text = "";
    }

    void Update()
    {
        if (revealing || current >= thresholds.Length) return;
        PlayerResources pr = PlayerResources.Instance;
        if (pr == null) return;

        Threshold t = thresholds[current];
        if (pr.GetEarned(t.resource) >= t.amount) StartCoroutine(Clear(t));
    }

    IEnumerator Clear(Threshold t)
    {
        revealing = true;

        if (goalLabel != null) goalLabel.text = "";
        if (revealLabel != null) revealLabel.text = $"<b>UNLOCKED: {t.revealTitle}</b>\n{t.revealText}";
        yield return new WaitForSeconds(revealSeconds);
        if (revealLabel != null) revealLabel.text = "";

        foreach (GameObject g in t.unlocks)
            if (g != null) g.SetActive(true);

        current++;
        if (goalLabel != null)
            goalLabel.text = current < thresholds.Length
                ? $"Next goal: {thresholds[current].goalText}"
                : "All unlocks complete!";

        revealing = false;
    }
}