using UnityEngine;

// Picking a grip or label in the Scene view selects the whole obstacle first.
[SelectionBase, DisallowMultipleComponent]
public sealed class ObstacleSelectionRoot : MonoBehaviour
{
}
