using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Pieces are authored per board. Unlisted solid obstacles remain fixed.
public class BoardSetup : MonoBehaviour
{
    public PuzzleBoard board;
    public Camera boardCamera;
    [Tooltip("Reflectors that rotate around a fixed pin.")]
    public Transform[] reflectors;
    [Tooltip("Obstacles that move by their center and turn by their rim.")]
    public Transform[] movableObstacles = System.Array.Empty<Transform>();
    public Button rotateLeft;
    public Button rotateRight;
    public Rect placementArea = Rect.MinMaxRect(-7.9f, -4f, 7.9f, 3.9f);

    Transform selected;
    bool turning;
    Collider2D selectedCollider;
    bool dragging;
    Vector2 grabOffset;
    float grabAngle;
    Color originalColor;
    readonly Collider2D[] hits = new Collider2D[32];
    readonly ContactFilter2D filter = ContactFilter2D.noFilter;
    float lastAspect;

    void FitBoard()
    {
        float aspect = boardCamera.aspect;
        if (Mathf.Approximately(aspect, lastAspect)) return;
        lastAspect = aspect;
        // HUD heights are measured on the 1600-unit wide reference canvas.
        float header = 44f * aspect / 1600f;
        float toolbar = 98f * aspect / 1600f;
        float size = Mathf.Max(8.75f / aspect, 4.65f / Mathf.Max(.35f, 1f - header - toolbar));
        boardCamera.orthographicSize = size;
        Vector3 center = boardCamera.transform.position;
        center.y = -.12f + (header - toolbar) * size;
        boardCamera.transform.position = center;
    }

    void Start() => Deselect();

    void Update()
    {
        FitBoard();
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
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.qKey.wasPressedThisFrame) RotateLeft();
        if (keyboard.eKey.wasPressedThisFrame) RotateRight();
    }

    void Pick(Vector2 point)
    {
        int count = Physics2D.OverlapCircle(point, .14f, filter, hits);
        for (int i = 0; i < count; i++)
        {
            var t = hits[i].transform;
            bool gate = t.TryGetComponent<Gate>(out _);
            var piece = t.GetComponent<BuilderReflector>();
            bool pinned = piece ? piece.pinned : System.Array.IndexOf(reflectors, t) >= 0;
            if (!gate && !pinned && !piece && System.Array.IndexOf(movableObstacles, t) < 0) continue;
            Select(t);
            grabOffset = (Vector2)t.position - point;
            // Treat the middle of a thin gate as a grip and both ends as handles.
            // For polygons, the inner region follows the same outline as the actual piece.
            if (gate)
            {
                var box = (BoxCollider2D)selectedCollider;
                float localY = t.InverseTransformPoint(point).y - box.offset.y;
                turning = Mathf.Abs(localY) > box.size.y * .33f;
            }
            else
            {
                Vector2 outerPoint = (Vector2)t.position + (point - (Vector2)t.position) / .66f;
                turning = pinned || !selectedCollider.OverlapPoint(outerPoint);
            }
            grabAngle = t.eulerAngles.z - PointerAngle(point);
            dragging = !pinned || grabOffset.sqrMagnitude > .20f * .20f;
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
        var gate = Instantiate(template, template.transform.parent);
        gate.gameObject.SetActive(true);
        Select(gate.transform);
        // Put purchases on a free spot below the launcher so they can be dragged into play.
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
        var sprite = selected.GetComponent<SpriteRenderer>();
        originalColor = sprite.color;
        sprite.color = Color.Lerp(originalColor, Color.white, .42f);
        rotateLeft.interactable = rotateRight.interactable = true;
    }

    public void Deselect()
    {
        if (selected) selected.GetComponent<SpriteRenderer>().color = originalColor;
        selected = null;
        selectedCollider = null;
        dragging = false;
        rotateLeft.interactable = rotateRight.interactable = false;
    }

    public void RotateLeft() => Turn(10);
    public void RotateRight() => Turn(-10);

    void Turn(float degrees)
    {
        if (board.CanEdit && selected) TryPose(selected.position, selected.eulerAngles.z + degrees);
    }

    bool TryPose(Vector2 position, float angle)
    {
        Vector3 oldPosition = selected.position;
        Quaternion oldRotation = selected.rotation;
        selected.SetPositionAndRotation(position, Quaternion.Euler(0,0,angle));
        Physics2D.SyncTransforms();
        Bounds bounds = selectedCollider.bounds;
        bool fits = placementArea.Contains(bounds.min) && placementArea.Contains(bounds.max)
            && Vector2.Distance(selectedCollider.ClosestPoint(board.LaunchPosition), board.LaunchPosition) > .25f;
        if (fits) fits = selectedCollider.Overlap(filter, hits) == 0;
        if (fits) return true;
        selected.SetPositionAndRotation(oldPosition, oldRotation);
        Physics2D.SyncTransforms();
        return false;
    }
}
