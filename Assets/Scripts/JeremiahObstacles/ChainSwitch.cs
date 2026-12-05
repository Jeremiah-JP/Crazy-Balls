using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Block))]
public class ChainSwitch : MonoBehaviour
{
    public ChainDoor[] doors;
    public LineRenderer linkLine;
    public Color linkIdleColor = new Color(0.95f, 0.76f, 0.29f, 0.45f);
    public Color linkActiveColor = new Color(0.95f, 0.76f, 0.29f, 1f);
    public UnityEvent onBroken;
    public UnityEvent onRestored;

    Block block;
    bool triggered;

    void Awake()
    {
        block = GetComponent<Block>();
    }

    void Start()
    {
        DrawLink();
        SetLinkColor(linkIdleColor);
    }

    void OnEnable()
    {
        if (!triggered) return;
        triggered = false;
        if (doors != null)
        {
            foreach (var d in doors) if (d) d.Close();
        }
        SetLinkColor(linkIdleColor);
        onRestored.Invoke();
    }

    void OnDisable()
    {
        if (triggered || !block || !block.Destroyed) return;
        triggered = true;
        if (doors != null)
        {
            foreach (var d in doors) if (d) d.Open();
        }
        SetLinkColor(linkActiveColor);
        onBroken.Invoke();
    }

    void DrawLink()
    {
        if (!linkLine || doors == null || doors.Length == 0 || !doors[0]) return;
        Vector3 a = transform.position;
        Vector3 b = doors[0].transform.position;
        linkLine.useWorldSpace = true;
        linkLine.positionCount = 3;
        linkLine.SetPosition(0, a);
        linkLine.SetPosition(1, new Vector3(b.x, a.y, a.z));
        linkLine.SetPosition(2, b);
    }

    void SetLinkColor(Color color)
    {
        if (!linkLine) return;
        linkLine.startColor = color;
        linkLine.endColor = color;
    }
}