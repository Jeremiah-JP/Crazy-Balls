using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BoardSetup : MonoBehaviour
{
    public PuzzleBoard board;
    public Camera boardCamera;
    [Tooltip("Reflectors that rotate around a fixed pin.")]
    public Transform[] reflectors;
    [Tooltip("Obstacles that move by their center and turn by their rim.")]
    public Transform[] movableObstacles = System.Array.Empty<Transform>();
    public Rect placementArea = Rect.MinMaxRect(-7.9f, -4f, 7.9f, 3.9f);

    Transform selected;
    bool turning;
    Collider2D selectedCollider;
    readonly List<Collider2D> selectedColliders = new List<Collider2D>();
    SpriteRenderer selectedSprite;
    bool dragging;
    Vector2 grabOffset;
    float grabAngle;
    Color originalColor;
    readonly Collider2D[] hits = new Collider2D[32];
    readonly ContactFilter2D filter = ContactFilter2D.noFilter;

    void Start() => Deselect();

    void Update()
    {
        if (!board.CanEdit) return;
        var mouse = Mouse.current;
        if (mouse == null) return;
        Vector2 point = boardCamera.ScreenToWorldPoint(mouse.position.ReadValue());
        if (mouse.leftButton.wasPressedThisFrame && !(EventSystem.current && EventSystem.current.IsPointerOverGameObject()))
            Pick(point);
        if (dragging && mouse.leftButton.isPressed && selected)
        {
            if (!turning) TryPose(point + grabOffset, selected.eulerAngles.z);
            else if ((point - (Vector2)selected.position).sqrMagnitude > .02f)
                TryPose(selected.position, PointerAngle(point) + grabAngle);
        }
        if (mouse.leftButton.wasReleasedThisFrame) dragging = false;
    }

    void Pick(Vector2 point)
    {
        int count = Physics2D.OverlapCircle(point, .14f, filter, hits);
        for (int i = 0; i < count; i++)
        {
            var t = hits[i].transform;
            bool gate = t.TryGetComponent<Gate>(out var router);
            var piece = t.GetComponent<BuilderReflector>();
            bool pinned = piece ? piece.pinned : System.Array.IndexOf(reflectors, t) >= 0;
            if (!gate && !pinned && !piece && System.Array.IndexOf(movableObstacles, t) < 0) continue;
            if (pinned && piece && piece.lockRotation) continue;
            Select(t);
            grabOffset = (Vector2)t.position - point;
            if (gate && !router.alternateExits)
            {
                var box = (BoxCollider2D)selectedCollider;
                float localY = t.InverseTransformPoint(point).y - box.offset.y;
                turning = Mathf.Abs(localY) > box.size.y * .33f;
            }
            else
            {
                Vector2 outerPoint = (Vector2)t.position + (point - (Vector2)t.position) / .66f;
                turning = (!piece || !piece.lockRotation) && !selectedCollider.OverlapPoint(outerPoint);
            }
            grabAngle = t.eulerAngles.z - PointerAngle(point);
            dragging = !pinned || turning;
            return;
        }
        Deselect();
    }

    float PointerAngle(Vector2 point)
    {
        Vector2 delta = point - (Vector2)selected.position;
        return Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
    }

    public bool PlaceNewGate(Gate template)
    {
        if (!board.CanEdit) return false;
        var gate = Instantiate(template, board.gateTemplate.transform.parent);
        gate.gameObject.SetActive(true);
        Select(gate.transform);
        for (int row = 0; row < 2; row++)
            for (int col = 0; col < 12; col++)
                if (TryPose(new Vector2(-6.8f + col * 1.15f, -2.6f + row * 2.5f), 0)) return true;
        Deselect();
        Destroy(gate.gameObject);
        return false;
    }

    void Select(Transform item)
    {
        Deselect();
        selected = item;
        selectedCollider = item.GetComponent<Collider2D>();
        selected.GetComponentsInChildren(selectedColliders);
        selectedSprite = selected.GetComponentInChildren<SpriteRenderer>();
        originalColor = selectedSprite.color;
        selectedSprite.color = Color.Lerp(originalColor, Color.white, .42f);
    }

    public void Deselect()
    {
        if (selectedSprite) selectedSprite.color = originalColor;
        selectedSprite = null;
        selectedColliders.Clear();
        selected = null;
        selectedCollider = null;
        dragging = false;
    }

    bool TryPose(Vector2 position, float angle)
    {
        Vector3 oldPosition = selected.position;
        Quaternion oldRotation = selected.rotation;
        selected.SetPositionAndRotation(position, Quaternion.Euler(0, 0, angle));
        Physics2D.SyncTransforms();
        if (FitsPlacement()) return true;
        selected.SetPositionAndRotation(oldPosition, oldRotation);
        Physics2D.SyncTransforms();
        return false;
    }

    bool FitsPlacement()
    {
        Vector2 muzzle = board.LaunchPosition;
        foreach (var part in selectedColliders)
        {
            if (!part.enabled) continue;
            Bounds bounds = part.bounds;
            if (!placementArea.Contains(bounds.min) || !placementArea.Contains(bounds.max)
                || Vector2.Distance(part.ClosestPoint(muzzle), muzzle) <= .25f) return false;

            int count = part.Overlap(filter, hits);
            for (int i = 0; i < count; i++)
                if (!hits[i].transform.IsChildOf(selected)) return false;
        }
        return true;
    }
}
