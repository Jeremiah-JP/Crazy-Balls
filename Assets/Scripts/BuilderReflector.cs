using UnityEngine;

// A dropped reflector is usable during setup without wiring it into a scene list.
[ExecuteAlways, DisallowMultipleComponent]
public sealed class BuilderReflector : MonoBehaviour
{
    [Tooltip("Pin the center in place during setup. Players can still rotate the rim.")]
    public bool pinned;
    [Tooltip("Keep the angle fixed during player setup.")]
    public bool lockRotation;
    public GameObject moveGrip;
    public GameObject rotationGrips;

    void Update()
    {
        if (moveGrip && moveGrip.activeSelf == pinned) moveGrip.SetActive(!pinned);
        if (rotationGrips && rotationGrips.activeSelf == lockRotation) rotationGrips.SetActive(!lockRotation);
    }
}
