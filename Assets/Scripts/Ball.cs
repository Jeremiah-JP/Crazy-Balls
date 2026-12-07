using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Ball : MonoBehaviour
{
    public float minSpeed = 1.5f;
    public float maxSpeed = 20f;
    public float maxLifetime = 20f;

    Rigidbody2D rb;
    float life;
    bool broken;
    readonly HashSet<Gate> passedGates = new HashSet<Gate>();

    public Vector2 PreviousPosition { get; private set; }
    public float FireRemaining { get; private set; }
    public bool IsBurning => FireRemaining > 0f;
    public int HitDamage => IsBurning ? 2 : 1;

    public float Radius { get; private set; }
    public Vector2 IncomingVelocity { get; private set; }

    public void BeginStep()
    {
        PreviousPosition = rb.position;
        IncomingVelocity = rb.linearVelocity;
    }
    public Rigidbody2D Body => rb;
    public IEnumerable<Gate> PassedGates => passedGates;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Radius = GetComponent<CircleCollider2D>().bounds.extents.x;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    public void Init(Vector2 velocity, IEnumerable<Gate> inheritedGates)
    {
        broken = false;
        life = 0f;
        passedGates.Clear();
        if (inheritedGates != null)
        {
            foreach (var g in inheritedGates) passedGates.Add(g);
        }
        rb.linearVelocity = velocity;
    }

    public void Ignite(float seconds) => FireRemaining = Mathf.Max(FireRemaining, seconds);

    public void LeaveGate(Gate gate) => passedGates.Remove(gate);

    public bool TryPass(Gate gate)
    {
        return !broken && passedGates.Add(gate);
    }

    public void Step(float dt)
    {
        if (broken) return;
        FireRemaining = Mathf.Max(0f, FireRemaining - dt);
        life += dt;
        if (life >= maxLifetime)
        {
            Break();
            return;
        }
        ClampSpeed();
    }

    void ClampSpeed()
    {
        Vector2 v = rb.linearVelocity;
        float s = v.magnitude;
        if (s > maxSpeed) rb.linearVelocity = v / s * maxSpeed;
        else if (s > 0.0001f && s < minSpeed) rb.linearVelocity = v / s * minSpeed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (broken) return;
        Block block = collision.collider.GetComponentInParent<Block>();
        if (block) block.Hit(HitDamage);
        var rail = collision.collider.GetComponentInParent<RailBumper>();
        if (rail && rail.isActiveAndEnabled) rail.Push(IncomingVelocity);
    }

    public void Break() => TryConsume();

    public bool TryConsume()
    {
        if (broken) return false;
        broken = true;
        GameManager.Instance.UnregisterBall(this);
        Destroy(gameObject);
        return true;
    }
}
