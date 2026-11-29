using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class SnowZippyLoading : MonoBehaviour
{
    public CanvasGroup overlay;
    public Image progress;
    public RectTransform runner;
    public RectTransform logo;
    public RectTransform[] crystals;
    public Text percentage;
    public Text status;
    public Button retry;

    float displayed;
    float opened;
    bool loading;
#if UNITY_WEBGL && !UNITY_EDITOR
    const float InitialProgress = .72f;
#else
    const float InitialProgress = 0f;
#endif

    void Awake() => DontDestroyOnLoad(gameObject);

    IEnumerator Start()
    {
        while (SnowZippyOrientation.IsBlocked) yield return null;
        opened = Time.unscaledTime;
        Show(0f, true);
        yield return null;
        yield return LoadMenu();
    }

    IEnumerator LoadMenu()
    {
        loading = true;
        retry.gameObject.SetActive(false);
        status.text = "Загрузка миров";
        var scene = SceneManager.LoadSceneAsync("Main", LoadSceneMode.Single);
        if (scene == null)
        {
            ShowError("Меню недоступно");
            yield break;
        }

        while (!scene.isDone)
        {
            Show(.65f * Mathf.Clamp01(scene.progress / .9f));
            yield return null;
        }

        status.text = "Подготовка персонажа";
        var menu = FindFirstObjectByType<LoadoutState>();
        if (menu == null)
        {
            ShowError("Меню недоступно");
            yield break;
        }

        float deadline = Time.unscaledTime + 25f;
        while (!menu.MenuReady)
        {
            float databases = (CharacterDatabase.progress + ThemeDatabase.progress) * .5f;
            Show(.65f + databases * .25f + menu.PreviewProgress * .09f);
            if (Time.unscaledTime >= deadline)
            {
                ShowError("Не удалось загрузить миры");
                yield break;
            }
            yield return null;
        }

        while (SnowZippyOrientation.IsBlocked) yield return null;

        do
        {
            Show(1f);
            yield return null;
        } while (displayed < .999f || Time.unscaledTime - opened < .8f);

        Show(1f, true);
        status.text = "Готово";
        float fade = 0f;
        while (fade < 1f)
        {
            fade += Time.unscaledDeltaTime / .27f;
            overlay.alpha = 1f - Mathf.SmoothStep(0f, 1f, fade);
            yield return null;
        }
        Destroy(gameObject);
    }

    public void Retry()
    {
        if (loading) return;
        displayed = 0f;
        opened = Time.unscaledTime;
        Show(0f, true);
        StartCoroutine(LoadMenu());
    }

    void ShowError(string message)
    {
        loading = false;
        status.text = message;
        retry.gameObject.SetActive(true);
    }

    void Show(float target, bool snap = false)
    {
        target = Mathf.Lerp(InitialProgress, 1f, target);
        displayed = snap ? target : Mathf.MoveTowards(displayed, Mathf.Max(displayed, target), Time.unscaledDeltaTime * 2.4f);
        progress.fillAmount = displayed;
        percentage.text = Mathf.FloorToInt(displayed * 100f) + "%";
        runner.anchoredPosition = new Vector2((displayed - .5f) * 382f, 0f);
    }

    void Update()
    {
        float t = Time.unscaledTime - opened;
        logo.anchoredPosition = new Vector2(208f, -103f + Mathf.Sin(t * 2.6f) * 3.5f);
        runner.localRotation = Quaternion.Euler(0f, 0f, -14f + Mathf.Sin(t * 7f) * 9f);
        for (int i = 0; i < crystals.Length; i++)
        {
            float pulse = .78f + .22f * Mathf.Sin(t * 3f + i * 1.8f);
            crystals[i].localScale = Vector3.one * pulse;
            crystals[i].localRotation = Quaternion.Euler(0f, 0f, t * (24f + 5f * i));
        }
    }
}
