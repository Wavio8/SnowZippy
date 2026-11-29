using UnityEngine;

public sealed class FrostlinePickup : MonoBehaviour
{
    [SerializeField] bool spins;
    [SerializeField] float bobScale = 1f;
    Vector3 origin;
    Quaternion facing;

    public void Configure(bool turn, float scale)
    {
        spins = turn;
        bobScale = scale;
    }

    void Awake()
    {
        origin = transform.localPosition;
        facing = transform.localRotation;
    }

    void Update()
    {
        float phase = Time.time + transform.parent.position.z * .19f;
        transform.localPosition = origin + Vector3.up * (.065f * bobScale * Mathf.Sin(phase * 3.9f));
        float heading = spins ? phase * 92f : Mathf.Sin(phase * 2.4f) * 24f;
        transform.localRotation = Quaternion.Euler(0, heading, 0) * facing;
    }
}
