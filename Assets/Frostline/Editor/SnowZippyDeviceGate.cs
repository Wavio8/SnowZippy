using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object=UnityEngine.Object;

internal static partial class FrostlineInterface
{
    internal static void InstallOrientation(Scene scene)
    {
        const string name="SnowZippy Orientation";
        GameObject old=scene.GetRootGameObjects().FirstOrDefault(root=>root.name==name);
        if(old!=null) Object.DestroyImmediate(old);
        var host=new GameObject(name,typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(SnowZippyOrientation));
        SceneManager.MoveGameObjectToScene(host,scene);
        var canvas=host.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=900;
        var scaler=host.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(430f,630f);
        scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;

        var baseGraphic=Block(host.transform,"Blocked screen",FrostlineArt.C("28254F"),null,false);
        Stretch(baseGraphic.rectTransform);
        baseGraphic.raycastTarget=true;
        var center=SafeRoot(baseGraphic.transform,"Rotate safe area");
        Sticker(center,"SnowZippy",SnowZippyArt("SnowZippy-Logo.png"),Center,new Vector2(0,154f),new Vector2(315f,111f));

        var phone=Paper(center,"Phone",Center,new Vector2(0,8f),new Vector2(59,105),Lagoon);
        phone.localRotation=Quaternion.Euler(0,0,-25f);
        var display=Block(phone,"Phone screen",FrostlineArt.C("4E51A4"));
        Place(display.rectTransform,Center,new Vector2(0,2f),new Vector2(45,77));
        var camera=Block(phone,"Camera cutout",SnowPaper);
        Place(camera.rectTransform,Top,new Vector2(0,-10f),new Vector2(14,4));
        var button=Block(phone,"Phone home bar",SnowPaper);
        Place(button.rectTransform,Bottom,new Vector2(0,8f),new Vector2(14,3));
        var arrow=Sticker(center,"Turn to the right",StorySprite("Back"),Center,new Vector2(70,20f),Vector2.one*48f);
        arrow.localRotation=Quaternion.Euler(0,0,148f);

        Words(center,"ПОВЕРНИТЕ ТЕЛЕФОН",29,Center,new Vector2(0,-105f),new Vector2(385,48),
            tint:Lagoon,display:true);
        Words(center,"Игра продолжится в горизонтальном положении.",17,Center,new Vector2(0,-152f),
            new Vector2(329,59),tint:SnowPaper);

        host.GetComponent<SnowZippyOrientation>().prompt=baseGraphic.gameObject;
        baseGraphic.gameObject.SetActive(false);
    }
}
