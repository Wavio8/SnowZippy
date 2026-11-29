using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public sealed class SnowSafeArea : MonoBehaviour
{
    Rect previous;
    Vector2Int size;

    void OnEnable() => Apply();

    void Update()
    {
        if (previous != Screen.safeArea || size.x != Screen.width || size.y != Screen.height)
            Apply();
    }

    void Apply()
    {
        previous = Screen.safeArea;
        size = new Vector2Int(Screen.width,Screen.height);
        if (size.x <= 0 || size.y <= 0 || previous.width <= 0f || previous.height <= 0f) return;
        var rect = (RectTransform)transform;
        rect.anchorMin = new Vector2(previous.xMin / size.x,previous.yMin / size.y);
        rect.anchorMax = new Vector2(previous.xMax / size.x,previous.yMax / size.y);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
