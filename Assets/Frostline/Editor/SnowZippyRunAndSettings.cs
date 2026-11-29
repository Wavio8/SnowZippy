using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

internal static partial class FrostlineInterface
{
    internal static void Game(GameState game)
    {
        FitSnow(game.canvas);
        var root = game.canvas.transform;
        Remove(root,"Snow HUD","Snow pause","Snow revive","Snow training");
        DeactivateChildren(root);
        RectTransform hud = SafeRoot(root,"Snow HUD");
        game.wholeUI = hud;

        var score = Paper(hud,"Run score",TopLeft,new Vector2(122,-53),new Vector2(212,69),FrostlineArt.C("C9EFFF"));
        Sticker(score,"Score comet",StorySprite("Trophy"),new Vector2(0,.5f),new Vector2(28,0),Vector2.one*37);
        Words(score,"СЧЁТ",13,new Vector2(0,.5f),new Vector2(82,17),new Vector2(58,20),TextAnchor.MiddleLeft,display:true);
        game.scoreText = Words(score,"0",34,new Vector2(0,.5f),new Vector2(112,-9),new Vector2(120,43),TextAnchor.MiddleLeft,display:true);
        var multiplier = Paper(score,"Multiplier",new Vector2(1,.5f),new Vector2(-30,-1),new Vector2(47,34),Lemon);
        game.multiplierText = Words(multiplier,"×1",19,Center,Vector2.zero,new Vector2(43,26),display:true);

        var distances = Paper(hud,"Distance and best",TopLeft,new Vector2(122,-113),new Vector2(212,41),SnowPaper);
        game.distanceText = Words(distances,"0 м",17,new Vector2(0,.5f),new Vector2(55,0),new Vector2(94,34),display:true);
        Words(distances,"РЕКОРД",11,new Vector2(1,.5f),new Vector2(-76,1),new Vector2(52,27),display:true);
        game.bestText = Words(distances,"0",16,new Vector2(1,.5f),new Vector2(-32,0),new Vector2(58,33),display:true);

        var hearts = Paper(hud,"Health shell",Top,new Vector2(0,-43),new Vector2(162,49),FrostlineArt.C("EDE7FF"));
        game.lifeRectTransform = SnowRegion(hearts,"Hearts",Center,Vector2.zero,new Vector2(150,44));
        game.fullHeart = StorySprite("Heart");
        game.emptyHeart = StorySprite("HeartEmpty");
        for (int i=0;i<3;i++)
            Sticker(game.lifeRectTransform,"Heart "+i,game.fullHeart,Center,new Vector2((i-1)*43,0),Vector2.one*38);

        var district = Paper(hud,"Area",Top,new Vector2(0,-93),new Vector2(256,31),SnowPaper);
        game.districtText = Words(district,"",15,Center,Vector2.zero,new Vector2(242,26),display:true);
        var stars = Paper(hud,"World stars",Top,new Vector2(0,-128),new Vector2(127,29),FrostlineArt.C("FFF1C4"));
        Sticker(stars,"Star",StorySprite("Star"),new Vector2(0,.5f),new Vector2(22,0),Vector2.one*21);
        game.winterStarsText = Words(stars,"Звёзды 0/3",13,Center,new Vector2(11,0),new Vector2(91,22),display:true);

        game.coinText=CurrencyChip(hud,"Coin",TopRight,new Vector2(-248,-47),new Vector2(113,50));
        game.premiumText=CurrencyChip(hud,"Crystal",TopRight,new Vector2(-124,-47),new Vector2(104,50));
        game.pauseButton = SnowButton(hud,"Pause","",TopRight,new Vector2(-44,-47),new Vector2(55,54),Lagoon,
            null, "Pause");
        AddTapArea(game.pauseButton,new Vector2(55,54),86);
        UnityEventTools.AddBoolPersistentListener(game.pauseButton.onClick,game.Pause,true);

        game.countdownText = Words(hud,"3",113,Center,new Vector2(0,62),new Vector2(235,145),tint:Color.white,display:true);
        AddShadow(game.countdownText,5f);
        game.powerupZone = SnowRegion(hud,"Active bonuses",new Vector2(0,.5f),new Vector2(150,140),new Vector2(272,74));
        var lineup=game.powerupZone.gameObject.AddComponent<HorizontalLayoutGroup>();
        lineup.childAlignment=TextAnchor.MiddleLeft;
        lineup.spacing=8;
        lineup.childControlHeight=lineup.childControlWidth=false;
        lineup.childForceExpandHeight=lineup.childForceExpandWidth=false;
        var inventory = SnowButton(hud,"Use stored bonus","",new Vector2(1,0),new Vector2(-76,72),new Vector2(70,70),Iris,
            game.trackManager.characterController.UseInventory);
        game.inventoryIcon = Block(inventory.transform,"Stored bonus",Color.white,StorySprite("Magnet"),false);
        game.inventoryIcon.preserveAspect=true;
        Place(game.inventoryIcon.rectTransform,Center,Vector2.zero,Vector2.one*43);

        var pause = Sheet(root,"Snow pause",new Vector2(503,375),out GameObject pauseOverlay);
        game.pauseMenu = (RectTransform)pauseOverlay.transform;
        SectionHeader(pause,"ПАУЗА","Pause",new Vector2(503,375),Lagoon);
        game.pauseScore = NumberTile(pause,"ТЕКУЩИЙ СЧЁТ","Trophy",new Vector2(-116,24),new Vector2(200,86),FrostlineArt.C("FFF1C7"));
        game.pauseDistance = NumberTile(pause,"ДИСТАНЦИЯ",null,new Vector2(116,24),new Vector2(200,86),FrostlineArt.C("E4F4FF"));
        SnowButton(pause,"Resume","ПРОДОЛЖИТЬ",Center,new Vector2(0,-65),new Vector2(353,56),Lime,game.Resume,font:24,impact:true);
        SnowButton(pause,"Exit","В ГЛАВНОЕ МЕНЮ",Center,new Vector2(0,-132),new Vector2(284,46),FrostlineArt.C("E2DBFF"),
            game.QuitToLoadout,"Back",font:18);
        pauseOverlay.SetActive(false);

        var revive = Sheet(root,"Snow revive",new Vector2(544,430),out GameObject reviveOverlay);
        game.gameOverPopup = reviveOverlay;
        SectionHeader(revive,"ЗАБЕГ ПРЕРВАН","Life",new Vector2(544,430),Iris);
        Sticker(revive,"Second chance",StorySprite("Life"),Center,new Vector2(-135,61),new Vector2(97,97));
        game.reviveScore = NumberTile(revive,"ТЕКУЩИЙ СЧЁТ","Trophy",new Vector2(82,59),new Vector2(223,93),FrostlineArt.C("FFF1C7"));
        game.reviveHint = Words(revive,"Вернись в забег с одним сердцем",18,Center,new Vector2(0,-19),new Vector2(467,35));
        game.premiumForLifeButton = SnowButton(revive,"Revive for crystals","ВОЗРОДИТЬСЯ  ·  3",Center,new Vector2(0,-78),
            new Vector2(314,57),Lime,game.PremiumForLife,"Crystal",font:19,impact:true);
        game.premiumCurrencyOwned = CurrencyChip(revive,"Crystal",TopRight,new Vector2(-77,-94),new Vector2(107,34));
        SnowButton(revive,"Finish run","К РЕЗУЛЬТАТАМ",Center,new Vector2(0,-151),new Vector2(262,46),FrostlineArt.C("E5DCFF"),
            game.GameOver,font:18);
        game.adsForLifeButton = SnowButton(revive,"Rewarded alternative","СМОТРЕТЬ ВИДЕО",Bottom,new Vector2(0,25),
            new Vector2(224,32),SnowPaper,game.ShowRewardedAd,font:14).gameObject;
        game.adsForLifeButton.SetActive(false);
        reviveOverlay.SetActive(false);

        var training = SafeRoot(root,"Snow training");
        var tutorialBadge = Paper(training,"Training step",Top,new Vector2(0,-93),new Vector2(164,31),FrostlineArt.C("FFF1C5"));
        game.tutorialValidatedObstacles = Words(tutorialBadge,"0/3",15,Center,Vector2.zero,new Vector2(154,27),display:true);
        game.sideSlideTuto = Lesson(training,"СМЕНИ ПОЛОСУ","Стрелки влево/вправо или свайп в сторону","Left or right",null);
        game.upSlideTuto = Lesson(training,"ПЕРЕПРЫГНИ БАРЬЕР","Пробел или свайп вверх","↑",null);
        game.downSlideTuto = Lesson(training,"ПОДКАТИСЬ ПОД БАРЬЕРОМ","S или свайп вниз","↓",null);
        game.finishTuto = Lesson(training,"ОБУЧЕНИЕ ПРОЙДЕНО","Миры открываются из главного меню","★",game.FinishTutorial);
    }

    static Text NumberTile(Transform parent,string caption,string icon,Vector2 at,Vector2 size,Color color)
    {
        var tile=Paper(parent,caption,Center,at,size,color);
        float shift=icon == null ? 0f : 19f;
        if (icon != null) Sticker(tile,icon,StorySprite(icon),new Vector2(0,.5f),new Vector2(32,0),Vector2.one*43);
        Words(tile,caption,13,Center,new Vector2(shift,20),new Vector2(size.x-50,25),display:true);
        return Words(tile,"0",32,Center,new Vector2(shift,-12),new Vector2(size.x-48,37),display:true);
    }

    static GameObject Lesson(Transform parent,string title,string instruction,string key,UnityAction finish)
    {
        var card = Paper(parent,title,Bottom,new Vector2(0,finish == null ? 79 : 110),
            new Vector2(506,finish == null ? 99 : 161),SnowPaper);
        var keyTile=Paper(card,"Action cue",new Vector2(0,.5f),new Vector2(54,0),new Vector2(72,68),Lemon);
        if (key=="Left or right")
        {
            var back=StorySprite("Back");
            Sticker(keyTile,"Left arrow",back,Center,new Vector2(-15f,0),Vector2.one*27f);
            var forward=Sticker(keyTile,"Right arrow",back,Center,new Vector2(15f,0),Vector2.one*27f);
            forward.localScale=new Vector3(-1f,1f,1f);
        }
        else if (key=="↑" || key=="↓")
        {
            var arrow=Sticker(keyTile,"Swipe arrow",StorySprite("Back"),Center,Vector2.zero,Vector2.one*38f);
            arrow.localRotation=Quaternion.Euler(0f,0f,key=="↑" ? -90f : 90f);
        }
        else
        {
            Sticker(keyTile,"Finished",StorySprite("Star"),Center,Vector2.zero,Vector2.one*40f);
        }
        Words(card,title,23,Center,new Vector2(45,finish == null ? 16 : 46),new Vector2(391,38),display:true);
        Words(card,instruction,16,Center,new Vector2(45,finish == null ? -20 : 10),new Vector2(392,31));
        if (finish != null)
            SnowButton(card,"Training finish","В МЕНЮ",Center,new Vector2(48,-42),new Vector2(205,43),Lime,finish,font:18);
        SetOnEnablePop(card.gameObject,card);
        card.gameObject.SetActive(false);
        return card.gameObject;
    }

    internal static void Results(GameOverState state)
    {
        FitSnow(state.canvas);
        Transform root=state.canvas.transform;
        Remove(root,"Snow results");
        DeactivateChildren(root);
        var card = Sheet(root,"Snow results",new Vector2(711,514),out _,true);
        SectionHeader(card,"РЕЗУЛЬТАТЫ ЗАБЕГА","Trophy",new Vector2(711,514),Lemon);
        state.scoreTotal=NumberTile(card,"ТЕКУЩИЙ СЧЁТ",null,new Vector2(-156,102),new Vector2(274,108),Lagoon);
        state.recordTotal=NumberTile(card,"МОЙ РЕКОРД","Trophy",new Vector2(156,102),new Vector2(274,108),Iris);
        var badge=Paper(card,"New record ribbon",Center,new Vector2(156,34),new Vector2(181,30),Lemon);
        Words(badge,"НОВЫЙ РЕКОРД",15,Center,Vector2.zero,new Vector2(171,25),display:true);
        state.newRecordBadge=badge.gameObject;

        state.distanceTotal=NumberTile(card,"ДИСТАНЦИЯ",null,new Vector2(-198,-33),new Vector2(170,79),SnowPaper);
        state.coinTotal=NumberTile(card,"МОНЕТЫ","Coin",new Vector2(0,-33),new Vector2(170,79),FrostlineArt.C("FFF1C7"));
        state.crystalTotal=NumberTile(card,"КРИСТАЛЛЫ","Crystal",new Vector2(198,-33),new Vector2(170,79),FrostlineArt.C("EBE2FF"));
        state.winterSummary=Words(card,"Звёзды зимнего мира",16,Center,new Vector2(0,-96),new Vector2(360,27));
        state.missionRewards=SnowButton(card,"Rewards","НАГРАДЫ",Center,new Vector2(0,-138),new Vector2(180,38),Lemon,
            state.missionPopup.CallOpen,"Missions",font:14);
        SnowButton(card,"Home","ГЛАВНОЕ МЕНЮ",Center,new Vector2(-153,-202),new Vector2(264,53),FrostlineArt.C("DCDFFF"),
            state.GoToLoadout,"Back",font:18);
        SnowButton(card,"Retry","ЕЩЁ ЗАБЕГ",Center,new Vector2(153,-202),new Vector2(264,53),Lime,state.RunAgain,font:25,impact:true);
        state.missionPopup.transform.SetParent(root,false);
        EnsureTopLayer(state.missionPopup.gameObject);
        state.missionPopup.gameObject.SetActive(false);
    }

    internal static void SnowSettings(SettingPopup settings)
    {
        Transform root=settings.transform;
        var confirmation=settings.confirmationPopup;
        confirmation.transform.SetParent(root,false);
        Remove(root,"Snow settings");
        DeactivateChildren(root);
        foreach (Graphic graphic in root.GetComponents<Graphic>()) graphic.enabled=false;
        Stretch((RectTransform)root);
        var card=Sheet(root,"Snow settings",new Vector2(565,478),out _);
        SectionHeader(card,"НАСТРОЙКИ","Settings",new Vector2(565,478),Lagoon);
        SnowButton(card,"Close","",TopRight,new Vector2(-49,-39),new Vector2(43,39),SnowPaper,settings.Close,"Back");
        settings.masterSlider = SoundSlider(card,"Общая громкость",100,Lagoon,settings.MasterVolumeChangeValue);
        settings.musicSlider = SoundSlider(card,"Музыка",23,Iris,settings.MusicVolumeChangeValue);
        settings.masterSFXSlider = SoundSlider(card,"Эффекты",-54,Lime,settings.MasterSFXVolumeChangeValue);
        SnowButton(card,"Reset","СБРОСИТЬ ПРОГРЕСС",Center,new Vector2(0,-159),new Vector2(305,45),
            FrostlineArt.C("FFDADF"),settings.DeleteData,font:17);
        SnowButton(card,"Done","ГОТОВО",Center,new Vector2(0,-210),new Vector2(204,38),Lime,settings.Close,font:16);
        EnsureTopLayer(confirmation.gameObject);

        var reset=(RectTransform)confirmation.transform;
        Remove(reset,"Snow reset");
        DeactivateChildren(reset);
        foreach (Graphic graphic in reset.GetComponents<Graphic>()) graphic.enabled=false;
        Stretch(reset);
        var confirmCard=Sheet(reset,"Snow reset",new Vector2(494,313),out _);
        SectionHeader(confirmCard,"СБРОСИТЬ ПРОГРЕСС?","Settings",new Vector2(494,313),FrostlineArt.C("FFDADF"));
        Words(confirmCard,"Предметы, валюта и личный рекорд будут удалены.",19,Center,new Vector2(0,16),new Vector2(409,81));
        SnowButton(confirmCard,"Cancel","НАЗАД",Center,new Vector2(-108,-81),new Vector2(171,48),Lime,confirmation.Deny,font:19);
        SnowButton(confirmCard,"Confirm","СБРОСИТЬ",Center,new Vector2(108,-81),new Vector2(171,48),
            FrostlineArt.C("FFDADF"),confirmation.Confirm,font:19);
        confirmation.gameObject.SetActive(false);
    }

    static Slider SoundSlider(Transform parent,string title,int y,Color color,UnityAction<float> action)
    {
        var row=Paper(parent,title,Center,new Vector2(0,y),new Vector2(472,57),FrostlineArt.C("E8F4FF"));
        Words(row,title,17,new Vector2(0,.5f),new Vector2(115,0),new Vector2(203,45),TextAnchor.MiddleLeft,display:true);
        var track=SnowRegion(row,"Slider",new Vector2(1,.5f),new Vector2(-134,0),new Vector2(229,42));
        var rail=Block(track,"Rail",FrostlineArt.C("BDD2ED"));
        Place(rail.rectTransform,Center,Vector2.zero,new Vector2(214,14));
        var fillArea=SnowRegion(track,"Fill area",Center,Vector2.zero,Vector2.zero);
        Stretch(fillArea);
        fillArea.offsetMin=new Vector2(8,14);
        fillArea.offsetMax=new Vector2(-8,-14);
        var fill=Block(fillArea,"Fill",color);
        Stretch(fill.rectTransform);
        var knobTrack=SnowRegion(track,"Knob area",Center,Vector2.zero,Vector2.zero);
        Stretch(knobTrack);
        knobTrack.offsetMin=new Vector2(9,0);
        knobTrack.offsetMax=new Vector2(-9,0);
        var knob=Block(knobTrack,"Knob",SnowPaper);
        knob.raycastTarget=true;
        Place(knob.rectTransform,Center,Vector2.zero,new Vector2(28,30));
        var hit=Block(track,"Slider hit area",Color.clear,null,false);
        hit.raycastTarget=true;
        Stretch(hit.rectTransform);
        hit.transform.SetAsFirstSibling();

        var slider=track.gameObject.AddComponent<Slider>();
        slider.fillRect=fill.rectTransform;
        slider.handleRect=knob.rectTransform;
        slider.targetGraphic=knob;
        slider.value=.8f;
        UnityEventTools.AddPersistentListener(slider.onValueChanged,action);
        return slider;
    }
}
