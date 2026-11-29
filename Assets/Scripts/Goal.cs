using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (GameManager.Instance.State != GameState.Running) return;
        if (other.TryGetComponent(out Ball _)) GameManager.Instance.ReachGoal();
    }
}
