using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class FrostlineDeveloperWallet : MonoBehaviour
{
    public GameObject panel;
    public Text balance;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    void Update()
    {
        var keyboard = Keyboard.current;
        if (!SnowZippyOrientation.IsBlocked && keyboard != null && keyboard.f9Key.wasPressedThisFrame && PlayerData.instance != null)
            Toggle();
    }

    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
        if (panel.activeSelf) Refresh();
    }

    public void AddCoins(int value) => Grant(value, 0);
    public void AddCrystals(int value) => Grant(0, value);

    void Grant(int coins, int crystals)
    {
        PlayerData data = PlayerData.instance;
        if (data == null || (coins <= 0 && crystals <= 0)) return;
        data.coins = (int)System.Math.Min(int.MaxValue, (long)data.coins + Mathf.Max(0, coins));
        data.premium = (int)System.Math.Min(int.MaxValue, (long)data.premium + Mathf.Max(0, crystals));
        data.Save();
        Refresh();
    }

    void Refresh() => balance.text = $"Монеты  {PlayerData.instance.coins:N0}     Кристаллы  {PlayerData.instance.premium:N0}";
#else
    void Awake() => gameObject.SetActive(false);
    public void Toggle() { }
    public void AddCoins(int value) { }
    public void AddCrystals(int value) { }
#endif
}
