using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-900)]
public sealed class SnowZippyOrientation : MonoBehaviour
{
    public GameObject prompt;
    static SnowZippyOrientation instance;
    bool webBlocked;
    bool blocked;
    float savedTimeScale;
    bool savedAudioPause;

    public static bool IsBlocked => instance != null && instance.blocked;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        UpdateGate();
    }

    void Update()
    {
        if (instance == this) UpdateGate();
    }

    void OnDestroy()
    {
        if (instance != this) return;
        SetBlocked(false);
        instance = null;
    }

    // Called by the WebGL template because the canvas can be letterboxed or hidden by the browser.
    public void SetWebOrientation(string orientation)
    {
        webBlocked = orientation == "portrait";
        UpdateGate();
    }

    public static bool NeedsRotation(bool touch,int width,int height) =>
        touch && width > 0 && height > 0 && width <= height;

    void UpdateGate()
    {
        bool touch = Application.isMobilePlatform || Touchscreen.current != null;
        SetBlocked(webBlocked || NeedsRotation(touch, Screen.width, Screen.height));
    }

    void SetBlocked(bool value)
    {
        if (blocked == value) return;
        blocked = value;
        prompt.SetActive(value);
        if (value)
        {
            savedTimeScale = Time.timeScale;
            savedAudioPause = AudioListener.pause;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }
        else
        {
            Time.timeScale = savedTimeScale;
            AudioListener.pause = savedAudioPause;
        }
    }
}
