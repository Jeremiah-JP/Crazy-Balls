using TMPro;
using UnityEngine;

[ExecuteAlways, SelectionBase, RequireComponent(typeof(Launcher))]
public sealed class ShooterIndicator : MonoBehaviour
{
    public TMP_Text ammo;
    public GameObject guide;
    Launcher shooter;
    int lastCount = -1;

    void OnEnable()
    {
        shooter = GetComponent<Launcher>();
        lastCount = -1;
    }

    void LateUpdate()
    {
        if (!ammo || !guide) return;
        var game = Application.isPlaying ? GameManager.Instance : null;
        bool ready = !game || game.State == GameState.Aiming;
        if (guide.activeSelf != ready) guide.SetActive(ready);
        int count = ready ? shooter.ballCount : shooter.RemainingToFire;
        if (lastCount != count)
        {
            ammo.SetText("×{0}", count);
            lastCount = count;
        }
        ammo.transform.rotation = Quaternion.identity;
    }
}
