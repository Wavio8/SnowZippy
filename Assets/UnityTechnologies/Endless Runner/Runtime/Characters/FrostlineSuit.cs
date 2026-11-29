using UnityEngine;

public sealed class FrostlineSuit : MonoBehaviour
{
    [SerializeField] Renderer suit;
    static readonly int Blinking = Shader.PropertyToID("_BlinkingValue");

    public void SetRenderer(Renderer value) => suit = value;

    void LateUpdate()
    {
        if (suit != null)
            suit.forceRenderingOff = Shader.GetGlobalFloat(Blinking) > 0.5f;
    }

    void OnDisable()
    {
        if (suit != null)
            suit.forceRenderingOff = false;
    }
}
