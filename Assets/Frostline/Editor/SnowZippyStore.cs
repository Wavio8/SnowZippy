using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

internal static partial class FrostlineInterface
{
    internal static void Shop(Canvas canvas,ShopUI shop)
    {
        FitSnow(canvas);
        canvas.sortingOrder=180;
        Transform root=canvas.transform;
        ShopList[] lists={shop.itemList,shop.characterList,shop.themeList};
        foreach (ShopList list in lists) list.transform.SetParent(root,false);
        Remove(root,"SnowZippy store");
        DeactivateChildren(root);
        foreach (Graphic graphic in root.GetComponents<Graphic>()) graphic.enabled=false;

        var store=Sheet(root,"SnowZippy store",new Vector2(1147,630),out _,true);
        SectionHeader(store,"МАГАЗИН","Shop",new Vector2(1147,630),Lagoon);
        SnowButton(store,"Back to menu","",TopLeft,new Vector2(48,-39),new Vector2(50,43),SnowPaper,shop.CloseScene,"Back");
        shop.coinCounter=CurrencyChip(store,"Coin",TopRight,new Vector2(-212,-39),new Vector2(110,40));
        shop.premiumCounter=CurrencyChip(store,"Crystal",TopRight,new Vector2(-91,-39),new Vector2(108,40));

        shop.selectedTab=Lemon;
        shop.normalTab=FrostlineArt.C("E4E9FF");
        shop.browsingTabs=new[]
        {
            SnowButton(store,"Bonuses","БОНУСЫ",Top,new Vector2(-190,-117),new Vector2(173,48),Lemon,shop.OpenItemList,"Magnet",font:17),
            SnowButton(store,"Pilots","ОБЛИКИ",Top,new Vector2(0,-117),new Vector2(173,48),shop.normalTab,shop.OpenCharacterList,"PilotWhite",font:17),
            SnowButton(store,"Worlds","МИРЫ",Top,new Vector2(190,-117),new Vector2(173,48),shop.normalTab,shop.OpenThemeList,"Summer",font:17)
        };
        shop.themeList.winterArt=SnowZippyArt("World-Winter.jpg");
        shop.themeList.summerArt=SnowZippyArt("World-Summer.jpg");
        shop.themeList.twilightArt=SnowZippyArt("World-Twilight.jpg");

        foreach (ShopList list in lists)
        {
            list.transform.SetParent(store,false);
            Place((RectTransform)list.transform,Center,new Vector2(0,-62),new Vector2(1084,398));
            Remove(list.transform,"Card scroll");
            DeactivateChildren(list.transform);
            foreach (var behavior in list.GetComponents<ScrollRect>()) behavior.enabled=false;
            foreach (var graphic in list.GetComponents<Graphic>()) graphic.enabled=false;

            var host=SnowRegion(list.transform,"Card scroll",Center,Vector2.zero,new Vector2(1080,391));
            var scroll=host.gameObject.AddComponent<ScrollRect>();
            var viewport=SnowRegion(host,"Viewport",Center,Vector2.zero,Vector2.zero);
            Stretch(viewport);
            var events=viewport.gameObject.AddComponent<Image>();
            events.color=Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            var content=SnowRegion(viewport,"Cards",Top,Vector2.zero,new Vector2(1067,374));
            content.pivot=new Vector2(.5f,1f);
            var grid=content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize=new Vector2(250,352);
            grid.spacing=new Vector2(16,13);
            grid.padding=new RectOffset(5,5,10,13);
            grid.childAlignment=TextAnchor.UpperCenter;
            grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount=4;
            var fit=content.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit=ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport=viewport;
            scroll.content=content;
            scroll.horizontal=false;
            scroll.movementType=ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity=25f;
            list.listRoot=content;
            list.gameObject.SetActive(false);
        }
        if (shop.cheatButton!=null) shop.cheatButton.gameObject.SetActive(false);
    }

    internal static void ShopEntry(GameObject root)
    {
        if (root.TryGetComponent(out ShopItemListItem item))
        {
            var t=(RectTransform)root.transform;
            Remove(t,"Snow product tile");
            DeactivateChildren(t);
            foreach (var graphic in t.GetComponents<Graphic>()) graphic.enabled=false;
            foreach (var layout in t.GetComponents<LayoutGroup>()) layout.enabled=false;
            foreach (var fit in t.GetComponents<ContentSizeFitter>()) fit.enabled=false;
            var card=Paper(t,"Snow product tile",Center,Vector2.zero,new Vector2(243,337),FrostlineArt.C("DCEFFF"));
            var imageWell=Paper(card,"Showcase",Top,new Vector2(0,-76),new Vector2(218,127),FrostlineArt.C("ACDFFF"));
            item.icon=Block(imageWell,"Artwork",Color.white,null,false);
            item.icon.preserveAspect=true;
            Place(item.icon.rectTransform,Center,Vector2.zero,new Vector2(189,114));
            item.nameText=Words(card,"Товар",21,Center,new Vector2(0,12),new Vector2(218,35),display:true);
            item.description=Words(card,"",15,Center,new Vector2(0,-28),new Vector2(212,40));
            item.countText=Words(card,"",13,Center,new Vector2(0,-62),new Vector2(198,23),display:true);
            item.countText.gameObject.SetActive(false);
            item.pricetext=CurrencyChip(card,"Coin",Center,new Vector2(-59,-95),new Vector2(104,33));
            item.premiumText=CurrencyChip(card,"Crystal",Center,new Vector2(57,-95),new Vector2(100,33));
            item.buyButton=SnowButton(card,"Buy","КУПИТЬ",Bottom,new Vector2(0,33),new Vector2(208,42),Lime,null,font:16,impact:true);
            item.buyLabel=item.buyButton.GetComponentInChildren<Text>();
            item.buyButtonSprite=item.disabledButtonSprite=Rounded();
        }
        else if (root.TryGetComponent(out PowerupIcon power))
        {
            var t=(RectTransform)root.transform;
            Remove(t,"Snow timed bonus");
            DeactivateChildren(t);
            foreach (var graphic in t.GetComponents<Graphic>()) graphic.enabled=false;
            foreach (var layout in t.GetComponents<LayoutGroup>()) layout.enabled=false;
            foreach (var fit in t.GetComponents<ContentSizeFitter>()) fit.enabled=false;
            t.sizeDelta=new Vector2(54,68);
            var tile=Paper(t,"Snow timed bonus",Center,Vector2.zero,new Vector2(54,64),Iris);
            power.icon=Block(tile,"Icon",Color.white,null,false);
            Place(power.icon.rectTransform,Center,new Vector2(0,8),Vector2.one*37);
            power.icon.preserveAspect=true;
            var track=Paper(tile,"Timer",Bottom,new Vector2(0,8),new Vector2(43,7),FrostlineArt.C("927ADC"));
            var fill=Block(track,"Remaining",Lemon);
            Stretch(fill.rectTransform);
            var slider=track.gameObject.AddComponent<Slider>();
            slider.fillRect=fill.rectTransform;
            slider.interactable=false;
            power.slider=slider;
        }
        else if (root.TryGetComponent(out MissionEntry mission))
        {
            MissionTile(mission);
        }
        else if (root.TryGetComponent(out AdsForMission offer))
        {
            NewMissionOffer(offer);
        }
        else
        {
            StyleStock(root);
        }
    }
}
