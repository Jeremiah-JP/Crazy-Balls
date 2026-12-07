using TMPro;
using UnityEngine;

public class Block : MonoBehaviour
{
    [Min(1)] public int health = 5;
    public TMP_Text label;
    public SpriteRenderer body;
    public Color fullColor = new Color(0.81f, 0.84f, 0.87f);
    public Color lowColor = new Color(0.42f, 0.46f, 0.51f);

    int maxHealth;

    public bool Destroyed => health <= 0;

    void Awake()
    {
        maxHealth = health;
        Refresh();
    }

    public void RestoreHealth()
    {
        health = maxHealth;
        gameObject.SetActive(true);
        Refresh();
    }

    public void Hit() => Hit(1);

    public void Hit(int damage)
    {
        if (Destroyed) return;
        health = Mathf.Max(0, health - damage);
        Refresh();
        if (Destroyed) gameObject.SetActive(false);
    }

    void Refresh()
    {
        if (label) label.text = health.ToString();
        if (body) body.color = Color.Lerp(lowColor, fullColor, maxHealth > 0 ? (float)health / maxHealth : 0f);
    }
}
