using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

internal static partial class FrostlineInterface
{
    internal static void SnowMissions(MissionUI missions)
    {
        Transform root=missions.transform;
        Remove(root,"Snow missions");
        DeactivateChildren(root);
        foreach (var graphic in root.GetComponents<Graphic>()) graphic.enabled=false;
        Stretch((RectTransform)root);
        var card=Sheet(root,"Snow missions",new Vector2(720,510),out _);
        SectionHeader(card,"ЗАДАНИЯ","Missions",new Vector2(720,510),Lemon);
        SnowButton(card,"Back","",TopRight,new Vector2(-53,-40),new Vector2(47,42),SnowPaper,missions.Close,"Back");
        Words(card,"Выполняй задания за кристаллы",17,Top,new Vector2(0,-89),new Vector2(595,35));
        var place=SnowRegion(card,"Mission cards",Center,new Vector2(0,-42),new Vector2(636,314));
        var columns=place.gameObject.AddComponent<VerticalLayoutGroup>();
        columns.spacing=13;
        columns.childControlHeight=false;
        columns.childControlWidth=true;
        columns.childForceExpandHeight=false;
        columns.childForceExpandWidth=true;
        columns.childAlignment=TextAnchor.UpperCenter;
        var serialized=new SerializedObject(missions);
        serialized.FindProperty("missionPlace").objectReferenceValue=place;
        serialized.FindProperty("rewardSound").objectReferenceValue=SnowZippyAudioAssets.Effect("Mission Reward");
        serialized.ApplyModifiedPropertiesWithoutUndo();
        if (PrefabUtility.IsPartOfPrefabInstance(missions))
            PrefabUtility.RecordPrefabInstancePropertyModifications(missions);
    }

    static void MissionTile(MissionEntry mission)
    {
        var t=(RectTransform)mission.transform;
        Remove(t,"Snow objective");
        DeactivateChildren(t);
        foreach(var layout in t.GetComponents<LayoutGroup>()) layout.enabled=false;
        foreach(var fit in t.GetComponents<ContentSizeFitter>()) fit.enabled=false;
        foreach(var graphic in t.GetComponents<Graphic>()) graphic.enabled=false;
        t.sizeDelta=new Vector2(636,91);
        var card=Paper(t,"Snow objective",Center,Vector2.zero,new Vector2(621,86),FrostlineArt.C("E6F4FF"));
        mission.background=card.Find("Face").GetComponent<Image>();
        mission.notCompletedColor=FrostlineArt.C("DDECFF");
        mission.completedColor=FrostlineArt.C("DDF7B8");
        Sticker(card,"Task",StorySprite("Missions"),new Vector2(0,.5f),new Vector2(44,0),Vector2.one*47);
        mission.descText=Words(card,"",19,new Vector2(0,.5f),new Vector2(240,3),new Vector2(328,68),TextAnchor.MiddleLeft,display:true);
        mission.rewardText=CurrencyChip(card,"Crystal",new Vector2(1,.5f),new Vector2(-178,0),new Vector2(82,41));
        var progress=Paper(card,"Progress badge",new Vector2(1,.5f),new Vector2(-77,0),new Vector2(102,39),SnowPaper);
        mission.progressText=Words(progress,"0/0",17,Center,Vector2.zero,new Vector2(95,33),display:true);
        mission.claimButton=SnowButton(card,"Claim","ЗАБРАТЬ",new Vector2(1,.5f),new Vector2(-77,0),new Vector2(116,43),Lime,null,font:16);
    }

    static void NewMissionOffer(AdsForMission offer)
    {
        var t=(RectTransform)offer.transform;
        Remove(t,"Snow mission offer");
        DeactivateChildren(t);
        foreach(var layout in t.GetComponents<LayoutGroup>()) layout.enabled=false;
        foreach(var fit in t.GetComponents<ContentSizeFitter>()) fit.enabled=false;
        foreach(var graphic in t.GetComponents<Graphic>()) graphic.enabled=false;
        t.sizeDelta=new Vector2(636,78);
        var target=SnowRegion(t,"Snow mission offer",Center,Vector2.zero,new Vector2(617,77));
        offer.newMissionText=Words(target,"НОВОЕ ЗАДАНИЕ",17,Center,new Vector2(-111,2),new Vector2(307,48),display:true);
        offer.adsButton=SnowButton(target,"New mission","СМОТРЕТЬ ВИДЕО",Center,new Vector2(141,2),new Vector2(214,42),Iris,
            offer.ShowAds,font:15);
    }
}
