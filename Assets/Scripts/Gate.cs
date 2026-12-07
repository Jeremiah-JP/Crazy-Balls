using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Gate : MonoBehaviour
{
    [Min(1)] public int multiplier = 2;
    [Tooltip("Route successive balls to two exits 90 degrees apart.")]
    public bool alternateExits;
    [Min(0f), Tooltip("Seconds of double damage granted by crossing a fire gate.")]
    public float fireSeconds;
    public bool HasEffect => fireSeconds > 0f || alternateExits || multiplier > 1;
    bool upperExit;
    public float spreadAngle = 10f;
    public SpriteRenderer body;
    public TMP_Text label;
    public Color color = new Color(0.44f, 0.83f, 0.69f);

    Vector2 center, normal, tangent;
    float halfWidth, halfLength;

    // Pieces are locked at launch. Cache the actual gate face in world units.
    public void PrepareCrossings()
    {
        upperExit = true;
        var box = GetComponent<BoxCollider2D>();
        center = transform.TransformPoint(box.offset);
        Vector2 across = transform.TransformVector(Vector2.right * box.size.x);
        Vector2 along = transform.TransformVector(Vector2.up * box.size.y);
        normal = across.normalized;
        tangent = along.normalized;
        halfWidth = across.magnitude * .5f;
        halfLength = along.magnitude * .5f;
    }

    public void CheckCrossing(Ball ball)
    {
        Vector2 before = ball.PreviousPosition - center;
        Vector2 after = ball.Body.position - center;
        float from = Vector2.Dot(before, normal);
        float to = Vector2.Dot(after, normal);
        float along = Vector2.Dot(before, tangent);
        if (Mathf.Abs(from) > halfWidth + ball.Radius || Mathf.Abs(along) > halfLength + ball.Radius)
            ball.LeaveGate(this);

        if ((from < 0f) == (to < 0f)) return;
        float crossing = Mathf.Lerp(along, Vector2.Dot(after, tangent), from / (from - to));
        if (Mathf.Abs(crossing) <= halfLength && ball.TryPass(this)) Route(ball);
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (label && !alternateExits)
            label.text = fireSeconds > 0f ? $"FIRE {fireSeconds:0.#}s\n2× DMG" : "x" + multiplier;
        if (body) body.color = color;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance.puzzle || GameManager.Instance.State != GameState.Running) return;
        if (!HasEffect) return;
        if (!other.TryGetComponent(out Ball ball)) return;
        if (ball.TryPass(this)) Route(ball);
    }

    void Route(Ball ball)
    {
        if (fireSeconds > 0f)
        {
            ball.Ignite(fireSeconds);
            return;
        }
        Vector2 v = ball.Body.linearVelocity;
        if (alternateExits)
        {
            Vector2 exit = Rotate(transform.right, upperExit ? 45f : -45f);
            ball.Body.linearVelocity = exit * v.magnitude;
            upperExit = !upperExit;
            return;
        }
        float step = spreadAngle / (multiplier - 1);
        float start = -spreadAngle * 0.5f;

        for (int i = 0; i < multiplier; i++)
        {
            Vector2 dir = Rotate(v, start + step * i);
            if (i == 0) ball.Body.linearVelocity = dir;
            else GameManager.Instance.SpawnBall(ball.Body.position, dir, ball.PassedGates, ball.FireRemaining);
        }
    }

    static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(r);
        float s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }
}