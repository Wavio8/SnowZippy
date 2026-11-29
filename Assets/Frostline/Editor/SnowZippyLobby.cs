using System;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;

internal static partial class FrostlineInterface
{
    internal static void SnowLoadout(LoadoutState state)
    {
        FitSnow(state.inventoryCanvas);
        Transform root=state.inventoryCanvas.transform;
        Remove(root,"SnowZippy Home","SnowZippy Lobby","Snow World Gallery");
        foreach (Transform child in root)
            if (child.name != "SettingPopup" && child.gameObject != state.missionPopup.gameObject)
                child.gameObject.SetActive(false);

        RectTransform lobby=SafeRoot(root,"SnowZippy Lobby");
        var motion=lobby.gameObject.AddComponent<SnowZippyMenuMotion>();

        var logo=SnowRegion(lobby,"Brand",TopLeft,new Vector2(217,-88),new Vector2(382,133));
        motion.logo=Sticker(logo,"SnowZippy",SnowZippyArt("SnowZippy-Logo.png"),Center,Vector2.zero,new Vector2(372,126));
        var logoStar=Sticker(logo,"Spark",StorySprite("Star"),Center,new Vector2(179,40),Vector2.one*21);

        var topRight=SnowRegion(lobby,"Profile wallet",TopRight,new Vector2(-191,-44),new Vector2(326,60));
        motion.coins=CurrencyChip(topRight,"Coin",Center,new Vector2(-102,0),new Vector2(119,48));
        motion.crystals=CurrencyChip(topRight,"Crystal",Center,new Vector2(25,0),new Vector2(109,48));
        SnowButton(topRight,"Settings","",Center,new Vector2(111,0),new Vector2(54,54),Lagoon,
            state.inventoryCanvas.GetComponentInChildren<SettingPopup>(true).Open,"Settings");

        var shortcuts=SnowRegion(lobby,"Side dock",new Vector2(0,.5f),new Vector2(103,-29),new Vector2(179,252));
        SnowButton(shortcuts,"Missions","ЗАДАНИЯ",Center,new Vector2(0,61),new Vector2(153,59),
            Lemon,state.missionPopup.CallOpen,"Missions",font:17);
        SnowButton(shortcuts,"Shop","МАГАЗИН",Center,new Vector2(0,-12),new Vector2(153,59),
            Lagoon,state.GoToStore,"Shop",font:17);
        var best=Paper(shortcuts,"Personal best",Center,new Vector2(0,-98),new Vector2(153,59),FrostlineArt.C("F2E4FF"));
        Sticker(best,"Personal best trophy",StorySprite("Trophy"),new Vector2(0,.5f),new Vector2(26,0),Vector2.one*37);
        Words(best,"МОЙ РЕКОРД",12,Center,new Vector2(17,16),new Vector2(103,22),display:true);
        motion.record=Words(best,"0",22,Center,new Vector2(17,-10),new Vector2(98,28),display:true);

        var gear=SnowRegion(lobby,"Zippy equipment",new Vector2(0,0),new Vector2(148,73),new Vector2(262,91));
        state.charNameDisplay=Words(gear,"Зиппи",21,Center,new Vector2(-17,25),new Vector2(190,31),display:true,tint:SnowInk);
        AddShadow(state.charNameDisplay,1f);
        state.skinButton=SnowButton(gear,"Change pilot","ОБЛИК",Center,new Vector2(-58,-14),new Vector2(126,57),
            Iris,null,"PilotWhite",font:14);
        UnityEventTools.AddIntPersistentListener(state.skinButton.onClick,state.ChangeCharacter,1);

        var bonus=SnowButton(gear,"Bonus","БОНУС",Center,new Vector2(72,-14),new Vector2(120,57),
            SnowPaper,null,font:16);
        state.powerupSelect=(RectTransform)bonus.transform;
        var label=bonus.GetComponentInChildren<Text>();
        label.rectTransform.anchoredPosition += new Vector2(10,3);
        state.powerupIcon=Block(bonus.transform,"Bonus icon",Color.white,StorySprite("StarEmpty"),false);
        state.noItemIcon=StorySprite("StarEmpty");
        Place(state.powerupIcon.rectTransform,new Vector2(0,.5f),new Vector2(21,0),Vector2.one*27);
        state.powerupCount=Words(bonus.transform,"",12,new Vector2(1,0),new Vector2(-23,8),new Vector2(37,15),display:true);
        UnityEventTools.AddIntPersistentListener(bonus.onClick,state.ChangeConsumable,1);

        var runArt=SnowZippyArt("SnowZippy-Run.png");
        var launchSize=new Vector2(310,310*runArt.rect.height/runArt.rect.width);
        var launch=SnowRegion(lobby,"Launch area",Bottom,new Vector2(-44,74),launchSize);
        var run=SnowRegion(launch,"Run",Center,Vector2.zero,launchSize);
        var runFace=Block(run,"Snow button face",Color.white,runArt,false);
        Stretch(runFace.rectTransform);
        runFace.raycastTarget=true;
        state.runButton=run.gameObject.AddComponent<Button>();
        state.runButton.targetGraphic=runFace;
        StyleColors(state.runButton);
        UnityEventTools.AddPersistentListener(state.runButton.onClick,state.StartGame);
        run.gameObject.AddComponent<SnowPressMotion>().clickSound=SnowZippyAudioAssets.Effect("UI Tap");
        Words(run,"В ЗАБЕГ",35,Center,new Vector2(0,-5),new Vector2(250,58),display:true)
            .resizeTextForBestFit=false;
        motion.play=runFace.rectTransform;

        var worlds=SnowRegion(lobby,"World shortcut",new Vector2(1,0),new Vector2(-126,87),new Vector2(214,128));
        SnowButton(worlds,"Choose world","МИРЫ",Center,new Vector2(0,17),new Vector2(188,66),
            Iris,state.OpenWorlds,"Summer",font:25,impact:true);
        var place=Paper(worlds,"Current world",Center,new Vector2(0,-35),new Vector2(178,31),SnowPaper);
        state.currentWorldName=Words(place,"Снежный мир",15,Center,Vector2.zero,new Vector2(166,28),display:true);

        motion.panels=Array.ConvertAll(new[] {logo,topRight,shortcuts,gear,launch,worlds},
            panel=>panel.gameObject.AddComponent<CanvasGroup>());
        motion.glints=new[]{logoStar};

        WorldGallery(root,state);
        var settings=state.inventoryCanvas.GetComponentInChildren<SettingPopup>(true);
        EnsureTopLayer(settings.gameObject);
        EnsureTopLayer(state.missionPopup.gameObject);
    }

    static void WorldGallery(Transform root,LoadoutState state)
    {
        var card=Sheet(root,"Snow World Gallery",new Vector2(1105,563),out GameObject overlay,true);
        SectionHeader(card,"ВЫБЕРИ МИР","Summer",new Vector2(1105,563),Lagoon);
        SnowButton(card,"Back","",TopRight,new Vector2(-53,-39),new Vector2(49,44),SnowPaper,state.CloseWorlds,"Back");
        state.worldGallery=overlay;
        string[] keys={FrostlineStory.WinterMap,ThemeDatabase.CityMap,"NightTime"};
        string[] names={"СНЕЖНЫЙ МИР","ЛЕТНИЙ ГОРОД","ЛЕДЯНЫЕ СУМЕРКИ"};
        string[] images={"World-Winter.jpg","World-Summer.jpg","World-Twilight.jpg"};
        string[] icons={"Winter","Summer","Night"};
        Color[] accents={Lagoon,Lemon,Iris};
        state.mapChoices=new LoadoutState.MapChoice[keys.Length];

        for(int i=0;i<keys.Length;i++)
        {
            Vector2 at=new Vector2((i-1)*344f,17);
            var button=SnowButton(card,"World "+keys[i],"",Center,at,new Vector2(320,319),accents[i],null);
            Sticker(button.transform,"World preview",SnowZippyArt(images[i]),Top,new Vector2(0,-114),new Vector2(293,201));
            var selected=Paper(button.transform,"Selected accent",TopLeft,new Vector2(60,-31),new Vector2(86,28),Lime);
            Words(selected,"ВЫБРАН",13,Center,Vector2.zero,new Vector2(82,24),display:true);
            var locked=Block(button.transform,"World lock",Color.white,StorySprite("Lock"),false);
            Place(locked.rectTransform,TopRight,new Vector2(-40,-37),Vector2.one*44);
            Sticker(button.transform,icons[i],StorySprite(icons[i]),new Vector2(0,0),new Vector2(50,68),Vector2.one*52);
            Words(button.transform,names[i],21,new Vector2(.5f,0),new Vector2(17,76),new Vector2(245,43),display:true);
            var statusPanel=Paper(button.transform,"World status",Bottom,new Vector2(16,34),new Vector2(201,35),SnowPaper);
            var status=Words(statusPanel,"ВЫБРАТЬ",15,Center,Vector2.zero,new Vector2(190,29),display:true);
            UnityEventTools.AddStringPersistentListener(button.onClick,state.SelectMap,keys[i]);
            state.mapChoices[i]=new LoadoutState.MapChoice
            {
                key=keys[i],button=button,lockIcon=locked,selected=selected.gameObject,status=status
            };
        }

        state.storyStatus=Words(card,"Звёзды зимнего мира",17,Bottom,new Vector2(0,87),new Vector2(588,31),display:true);
        state.earnedStar=StorySprite("Star");
        state.emptyStar=StorySprite("StarEmpty");
        state.storyStars=new Image[3];
        Text[] objectives=new Text[3];
        for(int i=0;i<3;i++)
        {
            var goal=Paper(card,"Winter goal "+i,Bottom,new Vector2((i-1)*173,41),new Vector2(152,38),FrostlineArt.C("FFF2CC"));
            state.storyStars[i]=Block(goal,"Star",Color.white,state.emptyStar,false);
            Place(state.storyStars[i].rectTransform,new Vector2(0,.5f),new Vector2(25,0),Vector2.one*27);
            if(i==2) Sticker(goal,"Coin",StorySprite("Coin"),new Vector2(1,.5f),new Vector2(-18,0),Vector2.one*20);
            objectives[i]=Words(goal,"0",15,Center,new Vector2(11,0),new Vector2(100,31),display:true);
        }
        state.winterDistanceGoal=objectives[0];
        state.winterLongGoal=objectives[1];
        state.winterCoinsGoal=objectives[2];
        overlay.SetActive(false);
    }
}
