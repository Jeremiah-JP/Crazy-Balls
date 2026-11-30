using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    [Min(1)] public int health = 1;
    public TMP_Text label;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        RefreshLabel();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var game = GameManager.Instance;
        if (game.State != GameState.Running || !other.TryGetComponent(out Ball ball)) return;
        if (!game.puzzle)
        {
            game.ReachGoal();
            return;
        }
        if (health <= 0 || !ball.TryConsume()) return;
        health--;
        RefreshLabel();
        if (health > 0) return;
        gameObject.SetActive(false);
        game.TargetDestroyed();
    }

    void RefreshLabel()
    {
        if (label) label.SetText("{0}", health);
    }
}
