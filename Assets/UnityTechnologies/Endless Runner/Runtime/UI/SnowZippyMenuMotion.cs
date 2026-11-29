using UnityEngine;
using UnityEngine.UI;

public sealed class SnowZippyMenuMotion : MonoBehaviour
{
    public CanvasGroup[] panels;
    public RectTransform logo;
    public RectTransform play;
    public RectTransform[] glints;
    public Text coins;
    public Text crystals;
    public Text record;

    float shownAt;
    int lastCoins;
    int lastCrystals;
    int lastRecord;

    void OnEnable()
    {
        shownAt = Time.unscaledTime;
        lastCoins = lastCrystals = lastRecord = -1;
        foreach (CanvasGroup section in panels) section.alpha = 0f;
    }

    void LateUpdate()
    {
        float elapsed = Time.unscaledTime - shownAt;
        for (int i = 0; i < panels.Length; i++)
        {
            CanvasGroup section = panels[i];
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((elapsed - i * .045f) * 4.3f));
            section.alpha = t;
            section.transform.localScale = Vector3.one * Mathf.Lerp(.92f, 1f, t);
        }

        logo.localRotation = Quaternion.Euler(0f, 0f, 1.05f * Mathf.Sin(elapsed * 1.65f));
        play.localScale = Vector3.one * (1f + .026f * Mathf.Sin(elapsed * 3.4f));
        for (int i = 0; i < glints.Length; i++)
        {
            float t = elapsed * (1.1f + i * .22f) + i * 1.23f;
            glints[i].localScale = Vector3.one * (.75f + Mathf.Sin(t * 2f) * .25f);
            glints[i].localRotation = Quaternion.Euler(0f, 0f, t * 20f);
        }

        PlayerData data = PlayerData.instance;
        if (data == null) return;
        if (lastCoins != data.coins)
        {
            lastCoins = data.coins;
            coins.text = lastCoins.ToString("N0");
        }
        if (lastCrystals != data.premium)
        {
            lastCrystals = data.premium;
            crystals.text = lastCrystals.ToString("N0");
        }
        if (record != null && lastRecord != data.PersonalBest)
        {
            lastRecord = data.PersonalBest;
            record.text = lastRecord.ToString("N0");
        }
    }
}
