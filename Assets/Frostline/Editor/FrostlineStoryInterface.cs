using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static partial class FrostlineInterface
{
    static readonly Dictionary<string, string> Russian = new(StringComparer.OrdinalIgnoreCase)
    {
        ["PLAY"] = "ИГРАТЬ",
        ["FROSTLINE RUN"] = "SnowZippy",
        ["START RUN"] = "В ЗАБЕГ",
        ["RECORDS"] = "РЕКОРДЫ",
        ["SETTINGS"] = "НАСТРОЙКИ",
        ["MISSIONS"] = "ЗАДАНИЯ",
        ["SUPPLY SHOP"] = "МАГАЗИН",
        ["SUPPLIES"] = "МАГАЗИН",
        ["FROSTLINE SUPPLIES"] = "МАГАЗИН СНАРЯЖЕНИЯ",
        ["STORE"] = "МАГАЗИН",
        ["SHOP"] = "МАГАЗИН",
        ["PREMIUM SHOP"] = "КРИСТАЛЛЫ",
        ["POWER-UPS"] = "БОНУСЫ",
        ["PILOTS"] = "ПИЛОТЫ",
        ["TRAILS"] = "КАРТЫ",
        ["ACCESSORIES"] = "АКСЕССУАРЫ",
        ["Characters"] = "ПИЛОТЫ",
        ["Themes"] = "КАРТЫ",
        ["Items"] = "БОНУСЫ",
        ["SCORE"] = "ОЧКИ",
        ["SCORE :"] = "ОЧКИ",
        ["DISTANCE"] = "ДИСТАНЦИЯ",
        ["Distance : X"] = "ДИСТАНЦИЯ",
        ["SUN SHARDS"] = "МОНЕТЫ",
        ["AURORA"] = "КРИСТАЛЛЫ",
        ["Currency"] = "Кристаллы",
        ["PAUSE"] = "ПАУЗА",
        ["RESUME"] = "ПРОДОЛЖИТЬ",
        ["RUN PAUSED"] = "ПАУЗА",
        ["RETURN TO CAMP"] = "В ЛАГЕРЬ",
        ["CAMP"] = "ЛАГЕРЬ",
        ["RUN COMPLETE"] = "ЗАБЕГ ЗАВЕРШЁН",
        ["RUN AGAIN"] = "ЕЩЁ ЗАБЕГ",
        ["FINISH RUN"] = "ЗАВЕРШИТЬ",
        ["EXPEDITION INTERRUPTED"] = "ЗАБЕГ ПРЕРВАН",
        ["REVIVE  ·  3 AURORA"] = "ОЖИТЬ · 3 КРИСТАЛЛА",
        ["AURORA SHARDS OWNED"] = "КРИСТАЛЛОВ",
        ["LEADERBOARD"] = "РЕКОРДЫ",
        ["BUY"] = "КУПИТЬ",
        ["Owned"] = "ОТКРЫТО",
        ["BACK"] = "НАЗАД",
        ["YES"] = "ДА",
        ["NO"] = "НЕТ",
        ["ABOUT"] = "ОБ ИГРЕ",
        ["DELETE DATA"] = "СБРОСИТЬ ПРОГРЕСС",
        ["Confirm!"] = "ПОДТВЕРЖДЕНИЕ",
        ["You will loose all bought items and currencies, are you sure?"] = "Предметы и валюта будут удалены. Сбросить прогресс?",
        ["MASTER"] = "ГРОМКОСТЬ",
        ["MUSIC"] = "МУЗЫКА",
        ["SFX"] = "ЭФФЕКТЫ",
        ["CONTINUE"] = "ПРОДОЛЖИТЬ",
        ["FIRST RUN INCLUDES TRAINING"] = "СНАЧАЛА КОРОТКОЕ ОБУЧЕНИЕ",
        ["CHANGE LANES"] = "СМЕНИ ПОЛОСУ",
        ["CHANGE LANES  /  JUMP  /  SLIDE"] = "СМЕНА ПОЛОСЫ  /  ПРЫЖОК  /  ПОДКАТ",
        ["JUMP THE LOW GATE"] = "ПЕРЕПРЫГНИ БАРЬЕР",
        ["SLIDE UNDER THE HIGH GATE"] = "ПРОЕДЬ ПОД БАРЬЕРОМ",
        ["TRAINING COMPLETE"] = "ОБУЧЕНИЕ ПРОЙДЕНО",
        ["Arrow keys or WASD. Swipe on touch."] = "Стрелки или WASD. На телефоне — свайпы.",
        ["Press Left or Right. On touch, swipe sideways."] = "Стрелка влево или вправо. На телефоне — свайп в сторону.",
        ["Press Up or Space. On touch, swipe up."] = "Стрелка вверх или пробел. На телефоне — свайп вверх.",
        ["Press Down or S. On touch, swipe down."] = "Стрелка вниз или S. На телефоне — свайп вниз.",
        ["Next"] = "ДАЛЕЕ",
        ["Prev"] = "НАЗАД",
        ["Watch Video"] = "СМОТРЕТЬ ВИДЕО",
        ["Enter Name"] = "Введи имя",
        ["Enter text..."] = "Введи имя",
        ["Char Name"] = "Пилот",
        ["ThemeName"] = "Карта",
        ["NAM"] = "Имя",
        ["Accessory"] = "Аксессуар",
        ["Loading"] = "Загрузка",
        ["Loading..."] = "Загрузка…",
        ["None"] = "Нет",
        ["Close"] = "ЗАКРЫТЬ",
        ["Get a new mission"] = "НОВОЕ ЗАДАНИЕ",
        ["REWARD"] = "НАГРАДА",
        ["CLAIM"] = "ЗАБРАТЬ",
    };

    internal static Sprite StorySprite(string name)
    {
        string path = FrostlineArt.Root + "/Art/StoryUI/" + name + ".png";
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null) return sprite;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("Missing artwork " + path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = name != "Winter-and-summer";
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = name == "Winter-and-summer" ? 2048 : 256;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void ButtonIcon(Button button, string artwork, bool left = true, float size = 30)
    {
        Remove(button.transform, "Artwork");
        var icon = Block(button.transform, "Artwork", Color.white, StorySprite(artwork), false);
        icon.preserveAspect = true;
        if (left)
        {
            Place(icon.rectTransform, new Vector2(0, .5f), new Vector2(size * .5f + 7, 0), Vector2.one * size);
            Text caption = button.GetComponentInChildren<Text>(true);
            var label = caption.rectTransform;
            label.anchorMin = new Vector2(0, .5f);
            label.anchorMax = new Vector2(1, .5f);
            label.offsetMin = new Vector2(size + 10, -12);
            label.offsetMax = new Vector2(-5, 12);
            caption.fontSize = 17;
            caption.horizontalOverflow = HorizontalWrapMode.Wrap;
            caption.verticalOverflow = VerticalWrapMode.Truncate;
            caption.resizeTextForBestFit = true;
            caption.resizeTextMinSize = 10;
            caption.resizeTextMaxSize = 17;
        }
        else
            Place(icon.rectTransform, new Vector2(.5f, .5f), Vector2.zero, Vector2.one * size);
    }

    internal static void Translate(GameObject root)
    {
        foreach (Text label in root.GetComponentsInChildren<Text>(true))
        {
            string old = label.text.Trim();
            if (label.font != Heading && label.font != Body)
                label.font = label.fontSize >= 36 ? Heading : Body;
            if (Russian.TryGetValue(old, out string value))
            {
                label.text = value;
                if (!label.resizeTextForBestFit && value.Length > 10 && label.rectTransform.rect.width > 10)
                {
                    label.resizeTextForBestFit = true;
                    label.resizeTextMaxSize = label.fontSize;
                    label.resizeTextMinSize = Mathf.Max(10, Mathf.FloorToInt(label.fontSize * .72f));
                }
            }
            else if (old.StartsWith("Trash Dash is a sample"))
                label.text = "SnowZippy · Сноузиппи";
        }
    }

    internal static void InstallDeveloperWallet(Scene scene)
    {
        GameObject old = scene.GetRootGameObjects().FirstOrDefault(root => root.name == "Developer Wallet");
        if (old != null) UnityEngine.Object.DestroyImmediate(old);
        var obj = new GameObject("Developer Wallet", typeof(Canvas), typeof(CanvasScaler),
            typeof(GraphicRaycaster), typeof(FrostlineDeveloperWallet));
        SceneManager.MoveGameObjectToScene(obj,scene);
        var canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;
        Reflow(canvas);
        var wallet = obj.GetComponent<FrostlineDeveloperWallet>();
        var panel = Block(obj.transform,"Developer panel",Ink);
        panel.raycastTarget = true;
        Place(panel.rectTransform,Vector2.one,new Vector2(-224,-221),new Vector2(365,270));
        wallet.panel = panel.gameObject;
        Label(panel.transform,"Developer title","РЕЖИМ РАЗРАБОТЧИКА",Heading,18,Gold,TextAnchor.MiddleCenter,
            new Vector2(.5f,.5f),new Vector2(0,95),new Vector2(334,32));
        wallet.balance=Label(panel.transform,"Wallet balance","",Body,15,Color.white,TextAnchor.MiddleCenter,
            new Vector2(.5f,.5f),new Vector2(0,55),new Vector2(335,28));

        Button Make(string text, string icon, Vector2 offset, float width)
        {
            Image bg=Block(panel.transform,text,Panel);
            bg.raycastTarget=true;
            var button=bg.gameObject.AddComponent<Button>();
            ButtonLook(button,text,Panel,Color.white,new Vector2(.5f,.5f),offset,new Vector2(width,40));
            if(icon!=null) ButtonIcon(button,icon,size:25);
            return button;
        }

        UnityEventTools.AddIntPersistentListener(Make("+100", "Coin",new Vector2(-79,7),135).onClick,wallet.AddCoins,100);
        UnityEventTools.AddIntPersistentListener(Make("+1 000", "Coin",new Vector2(79,7),135).onClick,wallet.AddCoins,1000);
        UnityEventTools.AddIntPersistentListener(Make("+10", "Crystal",new Vector2(-79,-43),135).onClick,wallet.AddCrystals,10);
        UnityEventTools.AddIntPersistentListener(Make("+100", "Crystal",new Vector2(79,-43),135).onClick,wallet.AddCrystals,100);
        UnityEventTools.AddPersistentListener(Make("ЗАКРЫТЬ · F9",null,new Vector2(0,-96),171).onClick,wallet.Toggle);
        panel.gameObject.SetActive(false);
    }
}
