using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PuzzleBoard : MonoBehaviour
{
    public Vector2 launchDirection = Vector2.right;
    public int startingBalls = 6;
    public int startingMoney = 4;
    public int gatePrice = 4;
    public int clearReward = 4;
    public Gate gateTemplate;
    public Goal[] targets;
    public BoardSetup setup;
    public Button buyButton;
    public Button launchButton;
    public Button replayRunButton;
    public GameObject toolbar;

    struct Entry
    {
        public int scene;
        public int balls;
        public int money;
    }

    static Entry? pending;
    Entry entry;
    GameManager game;
    int carried;
    bool loading;
    public Vector3 LaunchPosition => game.launcher.MuzzlePosition;
    public int Money { get; private set; }
    public bool CanEdit => game && !loading && game.State == GameState.Aiming;
    public bool AllCleared => System.Array.TrueForAll(targets, t => t.health == 0);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession() => pending = null;

    public void Begin(GameManager manager)
    {
        game = manager;
        int index = gameObject.scene.buildIndex;
        entry = pending.HasValue && pending.Value.scene == index ? pending.Value :
            new Entry { scene = index, balls = startingBalls, money = startingMoney };
        pending = null;
        Money = entry.money;
        game.launcher.ballCount = entry.balls;
        game.launcher.SetAim(launchDirection, 0);
    }

    public void BuyGate()
    {
        if (!CanEdit || Money < gatePrice) return;
        if (!setup.PlaceNewGate(gateTemplate)) return;
        Money -= gatePrice;
        RefreshHUD();
    }

    public void Launch()
    {
        if (!CanEdit) return;
        setup.Deselect();
        game.Fire(launchDirection);
    }

    public string Clear(int survivors)
    {
        carried = survivors;
        Money += clearReward;
        return $"Level clear!\n{carried} balls saved    +${clearReward} reward";
    }

    public void RefreshHUD()
    {
        if (!game) return;
        bool editing = CanEdit;
        toolbar.SetActive(editing);
        buyButton.interactable = editing && Money >= gatePrice;
        launchButton.interactable = editing && entry.balls > 0;
        int count = editing ? entry.balls : game.State == GameState.Won ? carried : game.RemainingBalls;
        game.ballsText.SetText("{0}", count);
        game.shotsText.SetText("${0}", Money);
        bool last = entry.scene + 1 >= SceneManager.sceneCountInBuildSettings;
        if (game.State == GameState.Won) game.nextButton.gameObject.SetActive(last || carried > 0);
        replayRunButton.gameObject.SetActive(entry.scene > 0 && (game.State == GameState.Lost || game.State == GameState.Won && !last));
        if (game.State == GameState.Won && carried == 0 && !last)
            game.resultText.text = "Level clear!  No balls left to carry.\nRetry to bring balls forward.";
    }

    public void Retry()
    {
        if (game.State == GameState.Won || game.State == GameState.Lost) Load(entry);
    }

    public void Advance()
    {
        if (game.State != GameState.Won) return;
        int next = entry.scene + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) { RestartRun(); return; }
        if (carried > 0) Load(new Entry { scene = next, balls = carried, money = Money });
    }

    public void RestartRun()
    {
        if (!game || (game.State != GameState.Won && game.State != GameState.Lost)) return;
        if (loading) return;
        loading = true;
        pending = null;
        SceneManager.LoadScene(0);
    }

    void Load(Entry next)
    {
        if (loading) return;
        loading = true;
        pending = next;
        SceneManager.LoadScene(next.scene);
    }
}
