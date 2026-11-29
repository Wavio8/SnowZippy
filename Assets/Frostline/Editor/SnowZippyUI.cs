using System;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

internal static partial class FrostlineInterface
{
    static readonly Color Lagoon = FrostlineArt.C("79E1FF");
    static readonly Color Iris = FrostlineArt.C("BBABFF");
    static readonly Color Lemon = FrostlineArt.C("FFD561");
    static readonly Color Lime = FrostlineArt.C("BEF577");
    static readonly Color Midnight = FrostlineArt.C("203B69");

    static readonly Vector2 Center = new(.5f,.5f);
    static readonly Vector2 Top = new(.5f,1f);
    static readonly Vector2 TopLeft = new(0f,1f);
    static readonly Vector2 TopRight = Vector2.one;
    static readonly Vector2 Bottom = new(.5f,0f);

    static void FitSnow(Canvas canvas)
    {
        Reflow(canvas);
        canvas.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    static RectTransform SafeRoot(Transform parent,string name)
    {
        RectTransform area = SnowRegion(parent,name,Center,Vector2.zero,Vector2.zero);
        Stretch(area);
        area.gameObject.AddComponent<SnowSafeArea>();
        return area;
    }

    static RectTransform Paper(Transform parent,string name,Vector2 anchor,Vector2 at,Vector2 size,Color color)
    {
        var root = SnowRegion(parent,name,anchor,at,size);
        var shadow = Block(root,"Depth",new Color(.17f,.27f,.51f,.42f));
        Stretch(shadow.rectTransform);
        shadow.rectTransform.anchoredPosition = new Vector2(0,-6);
        var face = Block(root,"Face",color);
        Stretch(face.rectTransform);
        var sheen = Block(root,"Ice highlight",new Color(1,1,1,.68f));
        sheen.rectTransform.anchorMin = new Vector2(.12f,1f);
        sheen.rectTransform.anchorMax = new Vector2(.88f,1f);
        sheen.rectTransform.offsetMin = new Vector2(0,-5);
        sheen.rectTransform.offsetMax = new Vector2(0,-2);
        return root;
    }

    static Text Words(Transform parent,string text,int size,Vector2 anchor,Vector2 at,Vector2 dimensions,
        TextAnchor align = TextAnchor.MiddleCenter,Color? tint = null,bool display = false)
    {
        var label = Label(parent,text.Length == 0 ? "Dynamic text" : text,text,display?Heading:Body,size,tint ?? SnowInk,align,anchor,at,dimensions);
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = Mathf.Max(11,Mathf.CeilToInt(size*.66f));
        label.resizeTextMaxSize = size;
        return label;
    }

    static Button SnowButton(Transform parent,string name,string caption,Vector2 anchor,Vector2 at,Vector2 size,
        Color face, UnityAction action, string icon = null, int font = 20, bool impact = false)
    {
        var root = SnowRegion(parent,name,anchor,at,size);
        var depth = Block(root,"Button depth",Color.Lerp(face,Midnight,.56f));
        Stretch(depth.rectTransform);
        depth.rectTransform.anchoredPosition = new Vector2(0,-5);
        var top = Block(root,"Button face",face);
        Stretch(top.rectTransform);
        top.raycastTarget = true;
        var gloss = Block(root,"Button gloss",new Color(1,1,1,.54f));
        gloss.rectTransform.anchorMin = new Vector2(.19f,1f);
        gloss.rectTransform.anchorMax = new Vector2(.81f,1f);
        gloss.rectTransform.offsetMin = new Vector2(0,-6);
        gloss.rectTransform.offsetMax = new Vector2(0,-3);
        var button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = top;
        StyleColors(button);
        ColorBlock colors = button.colors;
        colors.highlightedColor = Color.white;
        colors.pressedColor = FrostlineArt.C("DCE5FF");
        colors.disabledColor = FrostlineArt.C("B6C4DF");
        button.colors = colors;
        root.gameObject.AddComponent<SnowPressMotion>().clickSound=SnowZippyAudioAssets.Effect("UI Tap");

        float inset = 0f;
        if (icon != null)
        {
            float extent = Mathf.Min(size.y*.75f,impact ? 52f : 38f);
            Vector2 iconAnchor = caption.Length == 0 ? Center : new Vector2(0f,.5f);
            float iconX = caption.Length == 0 ? 0 : extent*.5f+12;
            Sticker(root,icon,StorySprite(icon),iconAnchor,new Vector2(iconX,0),Vector2.one*extent);
            if (caption.Length > 0) inset = extent+12;
        }
        if (caption.Length > 0)
            Words(root,caption,font,Center,new Vector2(inset*.5f,0),new Vector2(size.x-inset-12,size.y-6),
                display: impact);
        if (action != null) UnityEventTools.AddPersistentListener(button.onClick,action);
        return button;
    }

    static void AddTapArea(Button button,Vector2 size,float accessibleHeight)
    {
        var hit=Block(button.transform,"Touch target",Color.clear,null,false);
        float minWidth=size.x<=68f?82f:size.x;
        Place(hit.rectTransform,Center,Vector2.zero,new Vector2(minWidth,Mathf.Max(size.y,accessibleHeight)));
        hit.transform.SetAsFirstSibling();
        hit.raycastTarget=true;
    }

    static RectTransform Sheet(Transform parent,string name,Vector2 size,out GameObject overlay,bool opaque = false)
    {
        RectTransform blocker = SnowRegion(parent,name,Center,Vector2.zero,Vector2.zero);
        Stretch(blocker);
        var veil = Block(blocker,"Backdrop",opaque ? FrostlineArt.C("CDEEFF") : new Color(.13f,.22f,.45f,.33f),null,false);
        Stretch(veil.rectTransform);
        veil.raycastTarget = true;
        RectTransform safe = SafeRoot(blocker,"Usable screen");
        RectTransform form = Paper(safe,"SnowZippy card",Center,Vector2.zero,size,SnowPaper);
        blocker.gameObject.AddComponent<SnowPanelPop>().card = form;
        overlay = blocker.gameObject;
        return form;
    }

    static Text CurrencyChip(Transform parent,string icon,Vector2 anchor,Vector2 at,Vector2 size)
    {
        Transform part = Paper(parent,icon+" badge",anchor,at,size,icon == "Coin" ? FrostlineArt.C("FFF1C7") : FrostlineArt.C("EEE7FF"));
        Sticker(part,icon,StorySprite(icon),new Vector2(0,.5f),new Vector2(24,0),Vector2.one*31);
        return Words(part,"0",21,Center,new Vector2(16,0),new Vector2(size.x-43,size.y-7),TextAnchor.MiddleCenter,display:true);
    }

    static void SectionHeader(Transform root,string title,string icon,Vector2 size,Color color)
    {
        var header = Paper(root,"Header cap",Top,new Vector2(0,-39),new Vector2(size.x-30,58),color);
        Sticker(header,icon,StorySprite(icon),new Vector2(0,.5f),new Vector2(35,0),Vector2.one*43);
        Words(header,title,30,Center,new Vector2(14,0),new Vector2(size.x-114,47),display:true);
    }

    static void DeactivateChildren(Transform root)
    {
        foreach (Transform child in root)
            child.gameObject.SetActive(false);
    }

    static void SetOnEnablePop(GameObject root,RectTransform card)
    {
        var pop = root.GetComponent<SnowPanelPop>() ?? root.AddComponent<SnowPanelPop>();
        pop.card = card;
    }

    static void EnsureTopLayer(GameObject ui)
    {
        ui.transform.SetAsLastSibling();
    }

}
