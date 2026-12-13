using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SplitterGate : MonoBehaviour
{
    public float angleA = 0f;
    public float angleB = 60f;
    public bool startOnB = false;
    public bool keepSpeed = true;
    public float exitSpeed = 12f;
    public bool snapToCenter = true;
    public bool resetWhenAiming = true;
    public Transform arrow;
    public AudioSource switchSound;

    public bool OnB { get; private set; }

    GameState lastState = GameState.Aiming;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        OnB = startOnB;
        UpdateArrow();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Ball ball = other.GetComponentInParent<Ball>();
        if (!ball) return;

        float angle = (OnB ? angleB : angleA) * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        float speed = keepSpeed ? ball.Body.linearVelocity.magnitude : exitSpeed;

        if (snapToCenter) ball.Body.position = transform.position;
        ball.Body.linearVelocity = dir * speed;

        OnB = !OnB;
        UpdateArrow();
        if (switchSound) switchSound.Play();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (!gm) return;
        if (resetWhenAiming && gm.State == GameState.Aiming && lastState != GameState.Aiming)
        {
            OnB = startOnB;
            UpdateArrow();
        }
        lastState = gm.State;
    }

    void UpdateArrow()
    {
        if (arrow) arrow.rotation = Quaternion.Euler(0f, 0f, OnB ? angleB : angleA);
    }
}
