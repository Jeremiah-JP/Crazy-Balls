using System.Collections.Generic;
using UnityEngine;

public enum FireMode { Stream, Burst, FromEachBall }

public class Launcher : MonoBehaviour
{
    [Header("Ball supply")]
    [InspectorName("Starting Balls"), Range(1, 300)] public int ballCount = 2;
    public FireMode fireMode = FireMode.Stream;
    public float burstSpread = 10f;
    public bool moveToLanding = true;

    [Header("Launch")]
    public float launchSpeed = 12f;
    public float interval = 0.08f;
    public float ballRadius = 0.1f;

    [Header("Landing")]
    public float minX = -8f;
    public float maxX = 8f;
    public float slideSpeed = 12f;

    [Header("Idle Balls")]
    public Transform idleBalls;
    public Sprite idleBallSprite;
    public Color idleBallColor = new Color(0.96f, 0.65f, 0.36f);
    public float idleBallScale = 0.2f;
    public float idleBallSpacing = 0.26f;
    public int idleSortingOrder = 5;
    public float maxPullDistance = 0.6f;

    public bool Finished { get; private set; } = true;
    public Vector2 AimDirection { get; private set; } = Vector2.up;
    public Transform muzzle;
    public Vector3 MuzzlePosition => muzzle ? muzzle.position : transform.position;
    public int RemainingToFire => firing ? ballCount - fired : 0;

    Quaternion sceneRotation;
    bool headingLocked;
    bool firing;
    int fired;
    float timer;
    bool sliding;
    float targetX;
    readonly List<Vector3> spawnPoints = new List<Vector3>();

    void Awake()
    {
        sceneRotation = transform.rotation;
        BuildIdleBalls();
        ResetPull();
        ShowIdle(true);
    }

    void Update()
    {
        if (!sliding) return;
        Vector3 p = transform.position;
        p.x = Mathf.MoveTowards(p.x, targetX, slideSpeed * Time.deltaTime);
        transform.position = p;
        if (Mathf.Approximately(p.x, targetX)) sliding = false;
    }

    public void LockSceneHeading()
    {
        headingLocked = true;
        AimDirection = sceneRotation * Vector3.right;
        transform.rotation = sceneRotation;
        ResetPull();
    }

    void LateUpdate()
    {
        if (headingLocked && transform.rotation != sceneRotation)
            transform.rotation = sceneRotation;
    }

    public void MoveTo(float x)
    {
        if (!moveToLanding) return;
        targetX = Mathf.Clamp(x, minX, maxX);
        sliding = true;
    }

    void BuildIdleBalls()
    {
        if (!idleBalls || !idleBallSprite) return;

        for (int i = idleBalls.childCount - 1; i >= 0; i--) Destroy(idleBalls.GetChild(i).gameObject);

        float start = -(ballCount - 1) * idleBallSpacing * 0.5f;
        for (int i = 0; i < ballCount; i++)
        {
            var go = new GameObject("IdleBall" + (i + 1));
            go.transform.SetParent(idleBalls, false);
            go.transform.localPosition = new Vector3(start + i * idleBallSpacing, 0f, 0f);
            go.transform.localScale = Vector3.one * idleBallScale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = idleBallSprite;
            sr.color = idleBallColor;
            sr.sortingOrder = idleSortingOrder;
        }
    }

    public void SetAim(Vector2 direction, float pull01)
    {
        if (headingLocked) return;
        AimDirection = direction.normalized;
        if (idleBalls) idleBalls.position = transform.position - (Vector3)(AimDirection * maxPullDistance * Mathf.Clamp01(pull01));
    }

    public void ResetPull()
    {
        if (idleBalls) idleBalls.position = transform.position;
    }

    public void ShowIdle(bool on)
    {
        if (idleBalls) idleBalls.gameObject.SetActive(on);
    }

    public void Fire(Vector2 direction)
    {
        if (!headingLocked) AimDirection = direction.normalized;
        sliding = false;
        ResetPull();
        CollectSpawnPoints();
        ShowIdle(false);
        firing = true;
        fired = 0;
        timer = 0f;
        Finished = false;
    }

    public void ResetAfterTest()
    {
        firing = false;
        Finished = true;
        ShowIdle(true);
    }

    void CollectSpawnPoints()
    {
        spawnPoints.Clear();
        if (fireMode != FireMode.FromEachBall || !idleBalls || idleBalls.childCount == 0) return;
        for (int i = 0; i < idleBalls.childCount; i++) spawnPoints.Add(idleBalls.GetChild(i).position);
    }

    public void Tick(float dt)
    {
        if (!firing) return;
        if (headingLocked && transform.rotation != sceneRotation)
            transform.rotation = sceneRotation;

        if (fireMode == FireMode.Stream)
        {
            timer -= dt;
            while (timer <= 0f && fired < ballCount)
            {
                Spawn(MuzzlePosition, AimDirection);
                timer += interval;
            }
        }
        else
        {
            float step = ballCount > 1 ? burstSpread / (ballCount - 1) : 0f;
            float startAngle = -burstSpread * 0.5f;
            while (fired < ballCount)
            {
                if (fireMode == FireMode.Burst)
                {
                    float angle = ballCount > 1 ? startAngle + step * fired : 0f;
                    Spawn(MuzzlePosition, Quaternion.Euler(0f, 0f, angle) * AimDirection);
                }
                else
                {
                    Vector3 point = spawnPoints.Count > 0 ? spawnPoints[fired % spawnPoints.Count] : MuzzlePosition;
                    Spawn(point, AimDirection);
                }
            }
        }

        if (fired >= ballCount)
        {
            firing = false;
            Finished = true;
        }
    }

    void Spawn(Vector3 position, Vector2 direction)
    {
        GameManager.Instance.SpawnBall(position, direction.normalized * launchSpeed, null);
        fired++;
    }
}