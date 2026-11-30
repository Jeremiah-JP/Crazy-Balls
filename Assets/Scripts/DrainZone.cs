using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DrainZone : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance.State != GameState.Running) return;
        if (!other.TryGetComponent(out Ball ball)) return;
        GameManager.Instance.ReportLanding(ball.transform.position);
        ball.Break();
    }
}
