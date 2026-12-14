using UnityEngine;

[RequireComponent(typeof(Ball), typeof(SpriteRenderer), typeof(TrailRenderer))]
public sealed class SceneBallTrail : MonoBehaviour
{
    // Existing custom boards may still have a single fire trigger assigned here.
    [HideInInspector] public Collider2D fireGate;
    [HideInInspector] public float duration = 5f;
    public Color hotColor = new Color32(255, 185, 79, 255);
    Ball ball;
    SpriteRenderer head;
    TrailRenderer streak;
    Color idleColor;

    void Awake()
    {
        ball = GetComponent<Ball>();
        head = GetComponent<SpriteRenderer>();
        streak = GetComponent<TrailRenderer>();
        idleColor = head.color;
        streak.emitting = false;
        streak.Clear();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == fireGate && GameManager.Instance.State == GameState.Running)
            ball.Ignite(duration);
    }

    void LateUpdate()
    {
        bool hot = ball.IsBurning;
        if (streak.emitting == hot) return;
        if (hot) streak.Clear();
        head.color = hot ? hotColor : idleColor;
        streak.emitting = hot;
    }
}
