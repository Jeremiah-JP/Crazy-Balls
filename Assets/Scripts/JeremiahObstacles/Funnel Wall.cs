using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FunnelWall : MonoBehaviour
{
    public Transform outlet;
    public float slideSpeed = 7f;
    public bool keepFasterSpeed = false;
    public float exitSpeed = 14f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        Slide(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        Slide(collision);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        Ball ball = collision.collider.GetComponentInParent<Ball>();
        if (!ball) return;

        Vector2 v = ball.Body.linearVelocity;
        if (v.sqrMagnitude < 0.0001f) return;
        ball.Body.linearVelocity = v.normalized * exitSpeed;
    }

    void Slide(Collision2D collision)
    {
        Ball ball = collision.collider.GetComponentInParent<Ball>();
        if (!ball || collision.contactCount == 0) return;

        Vector2 normal = collision.GetContact(0).normal;
        Vector2 tangent = new Vector2(-normal.y, normal.x);

        Vector2 goal;
        if (outlet)
        {
            goal = (Vector2)outlet.position - ball.Body.position;
        }
        else
        {
            goal = Vector2.down;
        }

        if (Vector2.Dot(tangent, goal) < 0f)
        {
            tangent = -tangent;
        }

        float speed = slideSpeed;
        if (keepFasterSpeed)
        {
            speed = Mathf.Max(slideSpeed, ball.Body.linearVelocity.magnitude);
        }

        ball.Body.linearVelocity = tangent * speed;
    }
}
