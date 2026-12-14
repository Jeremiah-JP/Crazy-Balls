using UnityEngine;

// Reads the existing target health. Goal owns all hit and win rules.
[RequireComponent(typeof(Goal))]
public sealed class CoreMeter : MonoBehaviour
{
    public Transform fill;
    Goal target;
    int startingHealth;
    int displayedHealth;

    void Awake()
    {
        target = GetComponent<Goal>();
        displayedHealth = startingHealth = Mathf.Max(1, target.health);
    }

    void LateUpdate()
    {
        if (target.health == displayedHealth) return;
        displayedHealth = target.health;
        float fraction = Mathf.Clamp01((float)displayedHealth / startingHealth);
        fill.localScale = new Vector3(fraction, 1f, 1f);
        fill.localPosition = Vector3.left * ((1f - fraction) * .5f);
    }
}
