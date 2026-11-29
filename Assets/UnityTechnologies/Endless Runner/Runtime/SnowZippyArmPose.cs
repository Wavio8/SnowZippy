using System.Linq;
using UnityEngine;

/// <summary>Positions the pointing finger rather than driving the whole glove into a target.</summary>
internal sealed class SnowZippyArmPose
{
    readonly Transform shoulder;
    readonly Transform forearm;
    readonly Transform fingerMiddleJoint;
    readonly Transform fingerTipJoint;
    readonly Transform middle;
    readonly Transform midTip;
    readonly Transform pinky;
    readonly Transform pinkyTip;

    public SnowZippyArmPose(Transform[] rig,string side)
    {
        Transform Bone(string name) => rig.FirstOrDefault(bone => bone.name == name+"."+side);
        shoulder=Bone("UpperArm");
        forearm=Bone("LowerArm");
        fingerMiddleJoint=Bone("Index2");
        fingerTipJoint=Bone("Index3");
        middle=Bone("Middle2");
        midTip=Bone("Middle3");
        pinky=Bone("Pinky2");
        pinkyTip=Bone("Pinky3");
    }

    public bool Valid => shoulder!=null && forearm!=null && fingerTipJoint!=null && fingerMiddleJoint!=null;
    public Vector3 Shoulder => shoulder.position;
    public Vector3 Tip
    {
        get
        {
            Vector3 finger=fingerTipJoint.position-fingerMiddleJoint.position;
            return fingerTipJoint.position+finger*.65f;
        }
    }

    public void Tap(Transform button,float engage,float press)
    {
        if (!Valid || engage<=0f) return;
        Vector3 outside=button.forward;
        Vector3 target=button.TransformPoint(new Vector3(0f,-.019f,.052f));
        float clearance=Vector3.Distance(shoulder.position,forearm.position)*.115f;
        target += outside*(clearance+Mathf.Lerp(.23f,0f,press));
        target += button.right*Mathf.Lerp(.06f,0f,press);
        Vector3 pole=outside*.82f-Vector3.up*.62f;
        Reach(target,pole,engage);
        Curl(middle,midTip,engage*.82f);
        Curl(pinky,pinkyTip,engage*.84f);
    }

    public void Reach(Vector3 target,Vector3 pole,float weight)
    {
        if (!Valid || weight<=0f) return;
        Vector3 origin=shoulder.position;
        float upper=Vector3.Distance(origin,forearm.position);
        float lower=Vector3.Distance(forearm.position,Tip);
        Vector3 line=target-origin;
        if (upper<.001f || lower<.001f || line.sqrMagnitude<.000001f) return;
        Vector3 direction=line.normalized;
        float distance=Mathf.Clamp(line.magnitude,Mathf.Abs(upper-lower)+.001f,(upper+lower)*.994f);
        Vector3 bend=Vector3.ProjectOnPlane(pole,direction).normalized;
        if (bend.sqrMagnitude<.001f)
            bend=Vector3.ProjectOnPlane(forearm.position-origin,direction).normalized;
        float along=(upper*upper+distance*distance-lower*lower)/(2f*distance);
        float height=Mathf.Sqrt(Mathf.Max(0f,upper*upper-along*along));

        Vector3 elbowGoal=direction*along+bend*height;
        Aim(shoulder,forearm.position-origin,elbowGoal,weight);
        Aim(forearm,Tip-forearm.position,origin+direction*distance-forearm.position,weight);
    }

    void Curl(Transform joint,Transform end,float weight)
    {
        if (joint==null || end==null) return;
        Vector3 baseDirection=forearm.position-joint.position;
        Aim(joint,end.position-joint.position,baseDirection,weight);
    }

    static void Aim(Transform bone,Vector3 from,Vector3 to,float weight)
    {
        if (from.sqrMagnitude<.000001f || to.sqrMagnitude<.000001f) return;
        Quaternion desired=Quaternion.FromToRotation(from,to)*bone.rotation;
        bone.rotation=Quaternion.Slerp(bone.rotation,desired,weight);
    }

    public static void HoldHead(SnowZippyArmPose right,SnowZippyArmPose left,Transform head,Transform actor,float weight)
    {
        if (head==null || right==null || left==null || !right.Valid || !left.Valid || weight<=0f) return;
        float width=Vector3.Distance(left.Shoulder,right.Shoulder);
        Vector3 center=head.position+Vector3.up*(width*.47f)+actor.forward*(width*.15f);
        Vector3 shoulderSide=(right.Shoulder-left.Shoulder).normalized;
        right.Reach(center+shoulderSide*(width*.60f),shoulderSide-actor.forward*.27f,weight);
        left.Reach(center-shoulderSide*(width*.60f),-shoulderSide-actor.forward*.27f,weight);
    }

    public static float Ease(float start,float end,float time) =>
        Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(start,end,time));
}
