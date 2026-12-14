using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class Block : MonoBehaviour
{
    [Min(1)] public int health = 5;
    [Tooltip("Bonus money earned when this block is broken and the level is cleared.")]
    [Min(0)] public int cashReward;
    public TMP_Text label;
    public SpriteRenderer body;
    public Color fullColor = new Color(0.81f, 0.84f, 0.87f);
    public Color lowColor = new Color(0.42f, 0.46f, 0.51f);
    // Audio variables
    [FormerlySerializedAs("audioSource")] [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip blockHitClip;

    int maxHealth;

    public bool Destroyed => health <= 0;

    void Awake()
    {
        sfxSource = GameObject.FindGameObjectWithTag("SFXSource").GetComponent<AudioSource>();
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
        //effects
        CameraShake.Shake(0.04f, 0.03f);
        if (sfxSource)
        {
            sfxSource.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
            sfxSource.PlayOneShot(blockHitClip);
        }
        //logic
        health = Mathf.Max(0, health - damage);
        Refresh();
        if (Destroyed) gameObject.SetActive(false);
    }

    void Refresh()
    {
        if (label) label.text = cashReward > 0 ? $"{health} <size=65%>+${cashReward}</size>" : health.ToString();
        if (body) body.color = Color.Lerp(lowColor, fullColor, maxHealth > 0 ? (float)health / maxHealth : 0f);
    }
}
