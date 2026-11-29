using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public sealed class SnowPanelPop : MonoBehaviour
{
    public RectTransform card;
    CanvasGroup group;
    float time;

    void OnEnable()
    {
        group = GetComponent<CanvasGroup>();
        time = 0f;
        group.alpha = 0f;
    }

    void Update()
    {
        time += Time.unscaledDeltaTime;
        float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(time / .28f), 3f);
        group.alpha = ease;
        if (card != null && card.parent is RectTransform area)
        {
            float fit = Mathf.Min(1f,(area.rect.width-16f)/card.rect.width,(area.rect.height-14f)/card.rect.height);
            card.localScale = Vector3.one * (Mathf.Max(.1f,fit) *
                (Mathf.Lerp(.9f, 1f, ease) + Mathf.Sin(ease*Mathf.PI)*.025f));
        }
    }
}
