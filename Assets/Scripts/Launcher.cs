using UnityEngine;

public class Launcher : MonoBehaviour
{
    [Min(1)] public int ballCount = 2;
    public float launchSpeed = 12f;
    public float interval = 0.08f;
    public float ballRadius = 0.1f;
    public Transform idleBalls;
    public float maxPullDistance = 0.6f;

    public bool Finished { get; private set; } = true;
    public Vector2 AimDirection { get; private set; } = Vector2.up;
    public Vector3 MuzzlePosition => transform.position;
    public int RemainingToFire => firing ? ballCount - fired : 0;

    bool firing;
    int fired;
    float timer;

    void Awake()
    {
        ResetPull();
        ShowIdle(true);
    }

    public void SetAim(Vector2 direction, float pull01)
    {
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
        AimDirection = direction.normalized;
        ResetPull();
        ShowIdle(false);
        firing = true;
        fired = 0;
        timer = 0f;
        Finished = false;
    }

    public void Tick(float dt)
    {
        if (!firing) return;
        timer -= dt;
        while (timer <= 0f && fired < ballCount)
        {
            GameManager.Instance.SpawnBall(MuzzlePosition, AimDirection * launchSpeed, null);
            fired++;
            timer += interval;
        }
        if (fired >= ballCount)
        {
            firing = false;
            Finished = true;
        }
    }
}