using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Gate : MonoBehaviour
{
    [Min(1)] public int multiplier = 2;
    public float spreadAngle = 10f;
    public SpriteRenderer body;
    public TMP_Text label;
    public Color color = new Color(0.44f, 0.83f, 0.69f);

    Vector2 center, normal, tangent;
    float halfWidth, halfLength;

    // Pieces are locked at launch. Cache the actual gate face in world units.
    public void PrepareCrossings()
    {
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
        if (Mathf.Abs(crossing) <= halfLength && ball.TryPass(this)) Split(ball);
    }

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (label) label.text = "x" + multiplier;
        if (body) body.color = color;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance.puzzle || GameManager.Instance.State != GameState.Running) return;
        if (multiplier <= 1) return;
        if (!other.TryGetComponent(out Ball ball)) return;
        if (ball.TryPass(this)) Split(ball);
    }

    void Split(Ball ball)
    {
        Vector2 v = ball.Body.linearVelocity;
        float step = spreadAngle / (multiplier - 1);
        float start = -spreadAngle * 0.5f;

        for (int i = 0; i < multiplier; i++)
        {
            Vector2 dir = Rotate(v, start + step * i);
            if (i == 0) ball.Body.linearVelocity = dir;
            else GameManager.Instance.SpawnBall(ball.Body.position, dir, ball.PassedGates);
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