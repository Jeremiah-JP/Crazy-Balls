using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class AimInput : MonoBehaviour
{
    public Camera cam;
    public Launcher launcher;
    public LineRenderer aimLine;
    public float grabRadius = 1f;
    public float minDragDistance = 0.3f;
    public float fullPullDistance = 2f;
    public float maxAngleFromUp = 85f;
    public float previewLength = 8f;
    public float bounceLength = 2f;
    public LayerMask aimMask = ~0;

    bool dragging;
    Vector2 dragStart;
    Vector2 currentDirection;
    ContactFilter2D filter;
    readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();

    void Awake()
    {
        if (!cam) cam = Camera.main;
        filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(aimMask);
        HideLine();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;

        if (keyboard.rKey.wasPressedThisFrame)
        {
            gm.Retry();
            return;
        }

        if (gm.State == GameState.Running)
        {
            gm.FastForward = keyboard.spaceKey.isPressed;
            dragging = false;
            HideLine();
            return;
        }

        if (gm.State != GameState.Aiming)
        {
            HideLine();
            return;
        }

        Vector2 world = cam.ScreenToWorldPoint(mouse.position.ReadValue());

        if (mouse.leftButton.wasPressedThisFrame && !PointerOverUI())
        {
            if (Vector2.Distance(world, launcher.MuzzlePosition) <= grabRadius)
            {
                dragging = true;
                dragStart = world;
            }
        }

        if (!dragging) return;

        if (mouse.rightButton.wasPressedThisFrame)
        {
            Cancel();
            return;
        }

        Vector2 drag = dragStart - world;
        bool valid = drag.magnitude >= minDragDistance;

        if (valid)
        {
            currentDirection = ClampDirection(drag.normalized);
            launcher.SetAim(currentDirection, drag.magnitude / fullPullDistance);
            DrawPreview(currentDirection);
        }
        else
        {
            launcher.ResetPull();
            HideLine();
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            dragging = false;
            HideLine();
            if (valid) gm.Fire(currentDirection);
            else launcher.ResetPull();
        }
    }

    void Cancel()
    {
        dragging = false;
        launcher.ResetPull();
        HideLine();
    }

    Vector2 ClampDirection(Vector2 direction)
    {
        float angle = Vector2.SignedAngle(Vector2.up, direction);
        angle = Mathf.Clamp(angle, -maxAngleFromUp, maxAngleFromUp);
        return Quaternion.Euler(0f, 0f, angle) * Vector2.up;
    }

    void DrawPreview(Vector2 direction)
    {
        if (!aimLine) return;

        Vector2 origin = launcher.MuzzlePosition;
        hits.Clear();
        Physics2D.CircleCast(origin, launcher.ballRadius, direction, filter, hits, previewLength);

        RaycastHit2D nearest = default;
        bool found = false;
        foreach (var h in hits)
        {
            if (h.distance <= 0.001f) continue;
            if (!found || h.distance < nearest.distance)
            {
                nearest = h;
                found = true;
            }
        }

        aimLine.enabled = true;
        if (found)
        {
            Vector2 bounce = Vector2.Reflect(direction, nearest.normal);
            aimLine.positionCount = 3;
            aimLine.SetPosition(0, origin);
            aimLine.SetPosition(1, nearest.centroid);
            aimLine.SetPosition(2, nearest.centroid + bounce * bounceLength);
        }
        else
        {
            aimLine.positionCount = 2;
            aimLine.SetPosition(0, origin);
            aimLine.SetPosition(1, origin + direction * previewLength);
        }
    }

    void HideLine()
    {
        if (aimLine) aimLine.enabled = false;
    }

    bool PointerOverUI()
    {
        return EventSystem.current && EventSystem.current.IsPointerOverGameObject();
    }
}
