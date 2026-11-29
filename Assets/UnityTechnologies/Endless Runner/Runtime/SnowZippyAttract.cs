using System.Linq;
using UnityEngine;

public sealed class SnowZippyAttract : MonoBehaviour
{
    public Camera menuCamera;
    public Transform portal;
    public Transform orbit;
    public Camera cityView;
    public Camera snowView;
    public Transform portalSparkles;
    public GameObject menuDecoration;
    public Vector3 cameraHome;
    public Vector3 focus;
    public Transform remoteButton;
    public Light remoteLight;
    public AudioClip remoteSound;
    public AudioClip rippleSound;

    SnowZippyArmPose right;
    SnowZippyArmPose left;
    Transform head;
    Transform hero;
    Transform spine;
    bool shown;
    bool city;
    float elapsed;
    bool beeped;

    public void SetVisible(bool active)
    {
        shown = active;
        elapsed=0f;
        beeped=false;
        portal.gameObject.SetActive(active);
        menuDecoration.SetActive(active);
        UpdateViews();
    }

    public void ShowCity(bool selected)
    {
        city = selected;
        UpdateViews();
    }

    void UpdateViews()
    {
        cityView.enabled = shown && !city;
        snowView.enabled = shown && city;
    }

    public void Bind(Animator rig,Transform actor)
    {
        hero=actor;
        var bones=rig.GetComponentsInChildren<Transform>(true);
        right=new SnowZippyArmPose(bones,"R");
        left=new SnowZippyArmPose(bones,"L");
        head=bones.FirstOrDefault(bone=>bone.name=="Head");
        spine=bones.FirstOrDefault(bone=>bone.name=="Spine" || bone.name=="Chest");
    }

    void LateUpdate()
    {
        if (!shown || SnowZippyOrientation.IsBlocked) return;
        elapsed += Time.unscaledDeltaTime;
        float t=elapsed;
        float beat=t%10.8f;
        float press=Ease(2.23f,2.46f,beat)*(1f-Ease(2.50f,2.73f,beat));
        float startled=Ease(2.65f,3.03f,beat)*(1f-Ease(3.92f,4.91f,beat));
        float flash=Ease(2.42f,2.56f,beat)*(1f-Ease(2.57f,3.67f,beat));
        Vector3 offset = new Vector3(Mathf.Sin(t*.62f)*.29f,Mathf.Sin(t*.86f)*.074f,0f);
        menuCamera.transform.SetPositionAndRotation(cameraHome+offset,Quaternion.LookRotation(focus-cameraHome-offset));
        menuCamera.fieldOfView=41f+10f*Mathf.Max(0f,16f/9f-menuCamera.aspect);
        portal.localPosition = new Vector3(2.7f,2.16f+Mathf.Sin(t*1.4f)*.09f,4.15f);
        portal.localRotation = Quaternion.Euler(1f,-12f+Mathf.Sin(t*.71f)*4f,
            Mathf.Sin(t*.94f)*2.8f + Mathf.Sin(beat*34f)*flash*3.3f);
        portal.localScale=Vector3.one*(1f+.085f*flash);
        orbit.localRotation = Quaternion.Euler(0f,0f,t*17f);
        portalSparkles.localRotation = Quaternion.Euler(0f,0f,-t*12f);

        Camera view = city ? snowView : cityView;
        view.transform.localRotation = Quaternion.Euler(2.5f+Mathf.Sin(t*.9f)*1.3f,Mathf.Sin(t*.72f)*6f,0f);

        Vector3 cap=remoteButton.localPosition;
        cap.z=.134f-.026f*press;
        remoteButton.localPosition=cap;
        remoteLight.intensity=.18f+2.3f*flash;
        if (beat>=2.46f && beat<2.67f && !beeped)
        {
            beeped=true;
            MusicPlayer.PlayEffect(remoteSound,.53f);
            MusicPlayer.PlayEffect(rippleSound,.26f);
        }

        if (hero==null || right==null) return;
        float look=Ease(1.03f,2.15f,beat)*(1f-Ease(2.6f,3.25f,beat));
        float reaching=Ease(1.63f,2.28f,beat)*(1f-Ease(2.61f,2.92f,beat));
        float glance=Mathf.Sin(t*1.15f)*5.5f;
        hero.localRotation=Quaternion.Euler(-5f*look,176f+glance+30f*look,-8f*look+Mathf.Sin(beat*17f)*startled*2f);
        hero.localPosition=new Vector3(-.13f*reaching,-.063f*startled,0f);
        if (head!=null)
            head.rotation=Quaternion.Euler(10f*look-12f*startled,32f*look,6f*startled)*head.rotation;
        if (spine!=null)
            spine.localRotation*=Quaternion.Euler(0,0,Mathf.Sin(t*1.1f)*2f);

        right.Tap(remoteButton,reaching,press);
        SnowZippyArmPose.HoldHead(right,left,head,hero,startled*.99f);
    }

    static float Ease(float start,float end,float time)=>SnowZippyArmPose.Ease(start,end,time);
}
