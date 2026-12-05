using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FlipWedge : MonoBehaviour
{
    public float angleA = -40f;
    public float angleB = 40f;
    public bool startOnB = false;
    public bool resetWhenAiming = true;
    public Transform ghost;
    public AudioSource flipSound;

    public bool OnB { get; private set; }

    Rigidbody2D rb;
    GameState lastState = GameState.Aiming;

    float CurrentAngle => OnB ? angleB : angleA;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        SetState(startOnB);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.GetComponentInParent<Ball>()) return;
        SetState(!OnB);
        if (flipSound) flipSound.Play();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (!gm) return;
        if (resetWhenAiming && gm.State == GameState.Aiming && lastState != GameState.Aiming) SetState(startOnB);
        lastState = gm.State;
    }

    void LateUpdate()
    {
        if (ghost) ghost.rotation = Quaternion.Euler(0f, 0f, OnB ? angleA : angleB);
    }

    void SetState(bool b)
    {
        OnB = b;
        float angle = CurrentAngle;
        if (rb) rb.rotation = angle;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}