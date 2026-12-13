using UnityEngine;

[DisallowMultipleComponent]
public sealed class RailBumper : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Maximum distance pushed by a single ball hit. Lower values make the plate harder to push.")]
    [Min(0f)] public float travelPerHit = .23f;
    [Tooltip("Maximum movement speed along the rail, in world units per second.")]
    [Min(.01f)] public float slideSpeed = 3f;

    [Header("Rail Parts")]
    [SerializeField] Rigidbody2D body;
    public Transform startStop;
    public Transform endStop;
    float home;
    float destination;
    Vector2 Axis => ((Vector2)(endStop.position - startStop.position)).normalized;

    void Awake()
    {
        if (!body) body = GetComponent<Rigidbody2D>();
        home = Vector2.Dot(body.position - (Vector2)startStop.position, Axis);
        destination = home;
    }

    public void Push(Vector2 velocity)
    {
        float push = Vector2.Dot(velocity.normalized, Axis);
        float length = Vector2.Distance(startStop.position, endStop.position);
        destination = Mathf.Clamp(destination + push * travelPerHit, 0f, length);
    }

    public void Step(float dt)
    {
        Vector2 goal = (Vector2)startStop.position + Axis * destination;
        if (Vector2.SqrMagnitude(goal - body.position) > .000001f)
            body.MovePosition(Vector2.MoveTowards(body.position, goal, slideSpeed * dt));
    }

    public void ResetTravel()
    {
        destination = home;
        body.linearVelocity = Vector2.zero;
        body.position = (Vector2)startStop.position + Axis * home;
    }
}
