using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal static partial class FrostlineInterface
{
    static readonly Color SnowPaper = FrostlineArt.C("F4FBFF");
    static readonly Color SnowInk = FrostlineArt.C("183058");
    static readonly Color SnowLavender = FrostlineArt.C("8164E3");

    internal static Sprite SnowZippyArt(string asset)
    {
        string path = FrostlineArt.Root + "/Art/SnowZippy/" + asset;
        if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
            throw new InvalidOperationException("Missing SnowZippy artwork at " + path);

        bool alpha = path.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
        var compression = asset == "SnowZippy-Run.png"
            ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        if (importer.textureType != TextureImporterType.Sprite || importer.mipmapEnabled ||
            importer.maxTextureSize != 2048 || importer.alphaIsTransparency != alpha ||
            importer.textureCompression != compression)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            importer.alphaIsTransparency = alpha;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = compression;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    internal static void SnowLoading(Scene scene)
    {
        foreach (GameObject old in scene.GetRootGameObjects())
        {
            if (old.name == "SnowZippy Loader" || old.name == "Frostline Valley" ||
                old.name == "MenuEnvironment" || old.name == "MenUAnimation" ||
                old.GetComponent<Canvas>() != null && old.GetComponentInChildren<StartButton>(true) != null)
                Object.DestroyImmediate(old);
            else if (old.name == "Developer Wallet")
                old.SetActive(false);
        }

        var host = new GameObject("SnowZippy Loader",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),
            typeof(CanvasGroup),typeof(SnowZippyLoading));
        SceneManager.MoveGameObjectToScene(host,scene);
        var canvas = host.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        Reflow(canvas);
        var control = host.GetComponent<SnowZippyLoading>();
        control.overlay = host.GetComponent<CanvasGroup>();

        Image art = Block(host.transform,"Universe unrolling",Color.white,SnowZippyArt("Universe-Unrolling.jpg"),false);
        Stretch(art.rectTransform);
        art.raycastTarget = true;
        var cover = art.gameObject.AddComponent<AspectRatioFitter>();
        cover.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        cover.aspectRatio = art.sprite.rect.width / art.sprite.rect.height;

        Vector2 top = new Vector2(0f,1f);
        control.logo = Sticker(host.transform,"SnowZippy logo",SnowZippyArt("SnowZippy-Logo.png"),top,
            new Vector2(208,-103),new Vector2(347,118));
        var gauge = SnowRegion(host.transform,"Loading gauge",new Vector2(.5f,0f),new Vector2(0,62),new Vector2(445,82));
        var surface = Block(gauge,"Ice capsule",FrostlineArt.C("DFFAFF"));
        Place(surface.rectTransform,new Vector2(.5f,.5f),Vector2.zero,new Vector2(414,26));
        var rail = Block(surface.transform,"Rail",FrostlineArt.C("296892"));
        Place(rail.rectTransform,new Vector2(.5f,.5f),Vector2.zero,new Vector2(388,12));
        var fill = Block(surface.transform,"Actual loaded",FrostlineArt.C("B4FC57"),Rounded(),false);
        Place(fill.rectTransform,new Vector2(.5f,.5f),Vector2.zero,new Vector2(388,12));
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 0f;
        control.progress = fill;
        control.runner = Sticker(surface.transform,"Crystal marker",StorySprite("Crystal"),new Vector2(.5f,.5f),
            new Vector2(-191,0),new Vector2(26,30));

        control.status = Label(gauge,"Status","Загрузка миров",Body,17,Color.white,TextAnchor.MiddleLeft,
            new Vector2(.5f,.5f),new Vector2(-93,28),new Vector2(220,27));
        control.percentage = Label(gauge,"Progress caption","0%",Body,17,Color.white,TextAnchor.MiddleRight,
            new Vector2(.5f,.5f),new Vector2(169,28),new Vector2(74,27));
        AddShadow(control.status,1.4f);
        AddShadow(control.percentage,1.4f);

        var retry = TileButton(gauge,"Retry","ПОВТОРИТЬ",FrostlineArt.C("F8C765"),new Vector2(0,-32),new Vector2(145,36));
        UnityEventTools.AddPersistentListener(retry.onClick,control.Retry);
        control.retry = retry;
        retry.gameObject.SetActive(false);

        control.crystals = new[]
        {
            Sticker(host.transform,"Glint left",StorySprite("Star"),top,new Vector2(35,-62),Vector2.one * 13f),
            Sticker(host.transform,"Glint right",StorySprite("Star"),top,new Vector2(380,-138),Vector2.one * 17f),
            Sticker(gauge,"Glint on rail",StorySprite("Star"),new Vector2(.5f,.5f),new Vector2(219,3),Vector2.one * 16f)
        };
    }

    static RectTransform SnowRegion(Transform parent,string name,Vector2 anchor,Vector2 at,Vector2 size)
    {
        var rect = new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        Place(rect,anchor,at,size);
        return rect;
    }

    internal static RectTransform Sticker(Transform parent,string name,Sprite art,Vector2 anchor,Vector2 at,Vector2 size)
    {
        var image = Block(parent,name,Color.white,art,false);
        image.preserveAspect = true;
        Place(image.rectTransform,anchor,at,size);
        return image.rectTransform;
    }

    static Button TileButton(Transform parent,string name,string words,Color tint,Vector2 at,Vector2 size)
    {
        var button = new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button)).GetComponent<Button>();
        button.transform.SetParent(parent,false);
        ButtonLook(button,words,tint,SnowInk,new Vector2(.5f,.5f),at,size);
        return button;
    }

}
