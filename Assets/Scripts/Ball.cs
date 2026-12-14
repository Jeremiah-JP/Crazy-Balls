using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Ball : MonoBehaviour
{
    public float minSpeed = 1.5f;
    public float maxSpeed = 20f;
    public float maxLifetime = 20f;
    
    // Audio variables
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip wallHitClip;
    [SerializeField] private AudioClip railHitClip;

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
    
    //Particle system varibles
    [SerializeField] private ParticleSystem bounceParticles;
    private ParticleSystem bounceParticlesInstance;
    private bool returnAnimation;
    
    //Return effect
    private float lerpDuration = 0.6f;
    private float preLerpDuration = 1f;
    private SpriteRenderer spriteRenderer;
    private Color returnColor = Color.lightGreen;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Radius = GetComponent<CircleCollider2D>().bounds.extents.x;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        spriteRenderer = GetComponent<SpriteRenderer>();
        sfxSource = GameObject.FindGameObjectWithTag("SFXSource").GetComponent<AudioSource>();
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
        if (broken || returnAnimation) return;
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
        if (broken || returnAnimation) return;

        SpawnBounceParticles(collision); //Spawns bounce particles

        Block block = collision.collider.GetComponentInParent<Block>();
        if (block)
        {
            block.Hit(HitDamage);
        }
        var rail = collision.collider.GetComponentInParent<RailBumper>();
        if (rail && rail.isActiveAndEnabled)
        {
            if (sfxSource)
            {
                sfxSource.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
                sfxSource.PlayOneShot(railHitClip);
            }
            rail.Push(IncomingVelocity);
        }
        else if (sfxSource && !block && !rail)
        {
            sfxSource.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
            sfxSource.PlayOneShot(wallHitClip);
        }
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
    
    //Particle spawn
    private void SpawnBounceParticles(Collision2D collision)
    {
        //Defense
        if (!bounceParticles || collision.contactCount == 0) return;
        
        //Angle math
        ContactPoint2D contact = collision.GetContact(0);
        float angle = Mathf.Atan2(contact.normal.y, contact.normal.x) * Mathf.Rad2Deg - 90f;
        
        //Particle spawn
        bounceParticlesInstance = Instantiate(bounceParticles, contact.point, Quaternion.Euler(0f,0f,angle));
        
        //Getting color and particle size from Surface being bounced on
        SurfaceEffect surface = collision.collider.GetComponentInParent<SurfaceEffect>();
            if (surface) //if the surface (e.g. wall, block) has a surface effect
            {
                //applies custom effect properties
                var main = bounceParticlesInstance.main;
                main.startColor = surface.particleColor;
                main.startSize = surface.particleSize;
            }
        
        //Plays particle effect
        bounceParticlesInstance.Play();
    }

    //Return to launcher animation
    public void ReturnToOrigin(Vector3 returnTo)
    {
        if (broken || returnAnimation) return; //defense
        returnAnimation = true;
        
        //setting physics to zero so we can manipulate position independently
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.simulated = false; //turns physics off

        spriteRenderer.color = returnColor;
        StartCoroutine(LerpToCoroutine(transform.position, returnTo, lerpDuration, preLerpDuration));
    }
    //Coroutine to actually move the ball and do stuff after that
    private IEnumerator LerpToCoroutine (Vector3 start,Vector3 end, float duration, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime; //increments time elapsed
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        transform.position = end;
        TryConsume(); //destroys the ball only AFTER returning to origin
    }
}
