using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class SnowPressMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    public AudioClip clickSound;
    Button button;
    bool hover;
    bool pressed;
    float scale;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(PlayClick);
    }

    void OnEnable()
    {
        hover = pressed = false;
        scale = 1f;
    }

    void Update()
    {
        float aim = !button.interactable ? 1f : pressed ? .94f : hover ? 1.04f : 1f;
        scale = Mathf.Lerp(scale, aim,1f - Mathf.Exp(-Time.unscaledDeltaTime*22f));
        transform.localScale = Vector3.one * scale;
    }

    public void OnPointerEnter(PointerEventData eventData) => hover = true;
    public void OnPointerExit(PointerEventData eventData) { hover = false; pressed = false; }
    public void OnPointerDown(PointerEventData eventData) => pressed = true;
    public void OnPointerUp(PointerEventData eventData) => pressed = false;

    void PlayClick() => MusicPlayer.PlayEffect(clickSound);
}
