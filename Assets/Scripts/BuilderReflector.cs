using UnityEngine;

// A dropped reflector is usable during setup without wiring it into a scene list.
[DisallowMultipleComponent]
public sealed class BuilderReflector : MonoBehaviour
{
    [Tooltip("Pin the center in place during setup. Players can still rotate the rim.")]
    public bool pinned;
}
