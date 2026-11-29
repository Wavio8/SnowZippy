using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class SnowZippyIntro : MonoBehaviour
{
    public GameObject stage;
    public Camera shot;
    public Transform pilot;
    public Animator pilotAnimator;
    public Transform remote;
    public Transform rewindButton;
    public Transform pulse;
    public Transform fold;
    public Transform breakawayFloor;
    public Transform splitAhead;
    public Transform[] roadStrips;
    public Transform[] sparks;
    public Image flash;
    public AudioSource effects;
    public AudioClip buttonSound;
    public AudioClip ruptureSound;

    const float PressTime = 2.16f;
    const float FoldStart = 2.22f;
    const float EscapeTime = 3.15f;
    const float EndTime = 5.65f;
    const float Radius = 1.84f;
    static readonly int Moving = Animator.StringToHash("Moving");

    float shotTime;
    bool playing;
    bool pressed;
    SnowZippyArmPose right;
    SnowZippyArmPose left;
    Transform head;

    public void Play(Action startRunMusic, Action beginTutorial)
    {
        if (!playing) StartCoroutine(Sequence(startRunMusic, beginTutorial));
    }

    IEnumerator Sequence(Action startRunMusic, Action beginTutorial)
    {
        playing = true;
        pressed = false;
        shotTime = 0f;
        stage.SetActive(true);
        shot.enabled = true;
        flash.gameObject.SetActive(true);
        var bones = pilotAnimator.GetComponentsInChildren<Transform>(true);
        right = new SnowZippyArmPose(bones,"R");
        left = new SnowZippyArmPose(bones,"L");
        head = System.Array.Find(bones,bone => bone.name == "Head");
        while (shotTime < EndTime)
        {
            if (!SnowZippyOrientation.IsBlocked)
            {
                shotTime += Time.unscaledDeltaTime;
                Pose();
                if (shotTime >= FoldStart && startRunMusic != null)
                {
                    startRunMusic();
                    startRunMusic = null;
                }
            }
            yield return null;
        }

        while (SnowZippyOrientation.IsBlocked) yield return null;

        SetFlash(1f);
        shot.enabled = false;
        stage.SetActive(false);
        beginTutorial();

        float deadline = Time.unscaledTime + 4f;
        while (TrackManager.instance != null && TrackManager.instance.segments.Count < 2 && Time.unscaledTime < deadline)
            yield return null;

        float fade = 0f;
        while (fade < .3f)
        {
            if (!SnowZippyOrientation.IsBlocked)
            {
                fade += Time.unscaledDeltaTime;
                SetFlash(1f - Ease(0f,.3f,fade));
            }
            yield return null;
        }
        flash.gameObject.SetActive(false);
        playing = false;
    }

    void Pose()
    {
        float t = shotTime;
        float approach = Ease(0f, 1.26f, t);
        float reach = Ease(1.26f, 2.10f, t);
        float panic = Ease(2.26f, 3.06f, t);
        float escape = Mathf.Max(0f, t - EscapeTime);
        float running = 2.6f * escape + .68f * escape * escape;

        pilot.localPosition = new Vector3(Mathf.Lerp(-.72f, -.38f, approach), 0f, Mathf.Lerp(-2.7f, -.37f, approach) + running);
        pilot.localRotation = Quaternion.Euler(-6f * reach * (1f - panic),
            Mathf.Lerp(-37f, -23f, reach) * (1f - panic) - 108f * panic * (1f - Ease(3.04f, 3.53f, t)), 0f);
        pilotAnimator.SetBool(Moving, t < 1.03f || t >= EscapeTime);

        float foldEdge = FoldEdge(t);
        var front = new Vector3(-2.8f, 2.44f, 4.65f);
        var close = new Vector3(-1.56f, 1.82f, 2.75f);
        var profile = new Vector3(-5.58f, 3.68f, 4.8f);
        var chase = new Vector3(.03f, 2.86f, running - 4.15f);
        Vector3 position = Vector3.Lerp(front, close, Ease(0f, 1.9f, t));
        position = Vector3.Lerp(position, profile, Ease(2.20f, 3.09f, t));
        position = Vector3.Lerp(position, chase, Ease(3.66f, 4.76f, t));
        position.z = Mathf.Max(position.z, foldEdge + Radius + .58f);
        Vector3 focus = Vector3.Lerp(new Vector3(-.26f, 1.02f, -.66f), new Vector3(-.14f, 1.19f, .16f), approach);
        focus = Vector3.Lerp(focus, new Vector3(-.05f, 1.54f, -3.34f), Ease(2.23f, 3.1f, t));
        focus = Vector3.Lerp(focus, new Vector3(.03f, 1.06f, running + 2.4f), Ease(3.59f, 4.76f, t));
        if (Vector3.Distance(position, focus) < 1.2f) focus.z += 1.3f;
        float tremor = (1f - Ease(PressTime, 3.65f, t)) * Ease(PressTime, 2.3f, t);
        position += new Vector3(Mathf.Sin(t * 72f), Mathf.Sin(t * 95f), 0f) * (.075f * tremor);
        shot.transform.SetLocalPositionAndRotation(position, Quaternion.LookRotation(focus - position));
        shot.fieldOfView = Mathf.Lerp(43f, 53f, Ease(2.2f, 3.75f, t));

        var devicePosition = new Vector3(.24f - .20f * reach, 1.03f + .064f * Mathf.Sin(t * 4f), .48f - .25f * reach);
        devicePosition.y += (.24f * Ease(2.2f, 2.72f, t)) - (.55f * Ease(2.78f, 3.57f, t));
        remote.localPosition = devicePosition;
        remote.localRotation = Quaternion.LookRotation((position - devicePosition).normalized) * Quaternion.Euler(-18f, 0f, -13f + 7f * Mathf.Sin(t * 3f));
        Vector3 cap = rewindButton.localPosition;
        cap.z = .134f - .027f*PressDepth(t);
        rewindButton.localPosition = cap;

        if (t >= PressTime && !pressed)
        {
            pressed = true;
            effects.PlayOneShot(buttonSound, .7f);
            effects.PlayOneShot(ruptureSound, .72f);
        }

        float jump = Ease(2.20f, 2.69f, t);
        pulse.localPosition = devicePosition;
        pulse.localScale = Vector3.one * Mathf.Lerp(.22f, 5.2f, jump);
        pulse.gameObject.SetActive(t >= PressTime && t < 2.70f);

        UpdateFold(t, foldEdge);
        float hit = .28f * (Ease(2.15f, 2.24f, t) - Ease(2.24f, 2.48f, t));
        SetFlash(Mathf.Max(hit, Ease(5.19f, EndTime, t)));
    }

    static float FoldEdge(float t) => -20.1f + 13.2f * Ease(FoldStart, 3.19f, t) + 8.9f * Ease(3.05f, 5.45f, t);

    void UpdateFold(float t, float front)
    {
        for (int i = 0; i < roadStrips.Length; i++)
        {
            float original = 2f - i * .64f;
            float angle = Mathf.Max(0f, (front - original) / Radius);
            float z = original < front ? front - Radius * Mathf.Sin(angle) : original;
            float y = Radius * (1f - Mathf.Cos(angle));
            Transform strip = roadStrips[i];
            strip.gameObject.SetActive(angle < 5.05f);
            strip.localPosition = new Vector3(0f, y, z);
            strip.localRotation = Quaternion.Euler(angle * Mathf.Rad2Deg, 0f, 0f);
            strip.localScale = Vector3.one * (1f - Ease(4.3f, 5.05f, angle));
        }

        fold.gameObject.SetActive(t >= 2.25f && t < 5.53f);
        fold.localPosition = new Vector3(0f, Radius, front);
        fold.localRotation = Quaternion.Euler(-190f * Ease(2.24f, 5.41f, t), 0f, 0f);
        fold.localScale = Vector3.one * Ease(2.25f, 2.8f, t);
        breakawayFloor.localPosition = new Vector3(0f, -.47f, front - 17.55f);
        splitAhead.gameObject.SetActive(t > 2.36f);
        splitAhead.localScale = Vector3.one * Ease(2.36f, 3.55f, t);

        for (int i = 0; i < sparks.Length; i++)
        {
            float elapsed = t - 2.2f - i * .037f;
            Transform spark = sparks[i];
            spark.gameObject.SetActive(elapsed > 0f);
            float orbit = elapsed * (2.7f + i % 4) + i * 1.4f;
            float spread = Mathf.Clamp01(elapsed);
            spark.localPosition = new Vector3(Mathf.Sin(i * 3.73f) * (4.4f + spread),
                1.3f + Mathf.Cos(orbit) * (1.8f + spread), front - 1.7f + Mathf.Sin(orbit) * 2.7f);
            spark.localRotation = Quaternion.Euler(orbit * 67f, i * 37f, orbit * 36f);
            spark.localScale = Vector3.one * Mathf.Lerp(.075f, .34f, (i % 6) / 5f);
        }
    }

    static float PressDepth(float t) => Ease(1.95f,2.17f,t)*(1f-Ease(2.19f,2.48f,t));

    void LateUpdate()
    {
        if (!playing || !stage.activeSelf || SnowZippyOrientation.IsBlocked || right==null) return;
        float reach=Ease(1.36f,1.96f,shotTime)*(1f-Ease(2.24f,2.56f,shotTime));
        right.Tap(rewindButton,reach,PressDepth(shotTime));
        float panic=Ease(2.37f,2.73f,shotTime)*(1f-Ease(2.89f,3.22f,shotTime));
        SnowZippyArmPose.HoldHead(right,left,head,pilot,panic*.94f);
    }

    void SetFlash(float opacity) => flash.color = new Color(.81f, .98f, 1f, opacity);

    static float Ease(float from, float to, float time) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, time));
}
