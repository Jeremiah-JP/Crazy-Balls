using TMPro;
using UnityEngine;

[ExecuteAlways, SelectionBase]
[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    [InspectorName("Target Health"), Range(1, 500)] public int health = 1;
    public TMP_Text label;
    //audio effects
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip destroyClip;

    int initialHealth;

    public void RestoreHealth()
    {
        health = initialHealth;
        gameObject.SetActive(true);
        RefreshLabel();
    }

    void Awake()
    {
        if (!Application.isPlaying) return;
        initialHealth = health;
        GetComponent<Collider2D>().isTrigger = true;
        sfxSource = GameObject.FindGameObjectWithTag("SFXSource").GetComponent<AudioSource>();
        RefreshLabel();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (!Application.isPlaying && label && label.text != health.ToString()) RefreshLabel();
    }
#endif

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
        health = Mathf.Max(0, health - ball.HitDamage);
        CameraShake.Shake(0.06f, 0.05f);
        RefreshLabel();
        if (health > 0) return;
        gameObject.SetActive(false);
        if (sfxSource) //play sound
        {
            sfxSource.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
            sfxSource.PlayOneShot(destroyClip);
        }
        game.TargetDestroyed();
    }

    void RefreshLabel()
    {
        if (label) label.SetText("{0}", health);
    }
}
