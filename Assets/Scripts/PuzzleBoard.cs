using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PuzzleBoard : MonoBehaviour
{
    [Tooltip("Play and retry this board independently of the campaign.")]
    public bool standalone;
    [Tooltip("Return to the first level after clearing this campaign board.")]
    public bool endsCampaign;
    public int startingMoney = 4;
    public int gatePrice = 4;
    public int clearReward = 4;
    public Gate gateTemplate;
    public Gate splitterTemplate;
    [Min(0)] public int splitterPrice = 2;
    public Button buySplitterButton;
    public Gate fireGateTemplate;
    [Min(0)] public int fireGatePrice = 3;
    public Button buyFireGateButton;
    readonly List<RailBumper> rails = new List<RailBumper>();
    public Goal[] targets;
    public BoardSetup setup;
    public Button buyButton;
    public Button launchButton;
    public Button testButton;
    public Button stopRunButton;
    public TMP_Text levelHint;
    public LevelGoals goals;
    public bool IsTestRun { get; private set; }
    readonly List<Block> blocks = new List<Block>();
    string setupHint;
    public Button replayRunButton;
    public GameObject toolbar;

    struct Entry
    {
        public int scene;
        public int balls;
        public int money;
    }

    static Entry? pending;
    public static bool Retrying { get; private set; }
    Entry entry;
    GameManager game;
    int carried;
    bool loading;
    bool failReported;
    public Vector3 LaunchPosition => game.launcher.MuzzlePosition;
    public int Money { get; private set; }
    public bool CanEdit => game && game.launcher && targets.Length > 0 && !loading && game.State == GameState.Aiming;
    public bool AllCleared => System.Array.TrueForAll(targets, t => t.health == 0);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession()
    {
        pending = null;
        Retrying = false;
    }

    public void Begin(GameManager manager)
    {
        game = manager;
        var scene = gameObject.scene;
        setupHint = levelHint ? levelHint.text : "";
        var goalTargets = new List<Goal>();
        foreach (var root in scene.GetRootGameObjects())
        {
            if (!root.activeInHierarchy) continue;
            goalTargets.AddRange(root.GetComponentsInChildren<Goal>());
            rails.AddRange(root.GetComponentsInChildren<RailBumper>());
            blocks.AddRange(root.GetComponentsInChildren<Block>());
            if (!manager.launcher) manager.launcher = root.GetComponentInChildren<Launcher>();
        }
        targets = goalTargets.ToArray();
        if (!manager.launcher || targets.Length == 0)
        {
            Debug.LogError("Place a Shooter and at least one Numbered Target in the scene.", this);
            launchButton.interactable = false;
            if (testButton) testButton.interactable = false;
            return;
        }
        int index = scene.buildIndex;
        entry = pending.HasValue && pending.Value.scene == index ? pending.Value :
            new Entry { scene = index, balls = manager.launcher.ballCount, money = startingMoney };
        pending = null;
        Money = entry.money;
        game.launcher.ballCount = entry.balls;
        game.launcher.LockSceneHeading();
    }

    public void BuyGate() => Buy(gateTemplate, gatePrice);
    public void BuyFireGate() => Buy(fireGateTemplate, fireGatePrice);
    public void BuySplitter() => Buy(splitterTemplate, splitterPrice);

    void Buy(Gate item, int price)
    {
        if (!item || !CanEdit || Money < price) return;
        if (!setup.PlaceNewGate(item)) return;
        Money -= price;
        if (goals) goals.OnPurchase();
        RefreshHUD();
    }

    public void TestRun() => StartRun(true);
    public void Launch() => StartRun(false);

    void StartRun(bool practice)
    {
        if (!CanEdit) return;
        setup.Deselect();
        IsTestRun = practice;
        if (levelHint) levelHint.text = practice ? "Test run in progress" : setupHint;
        if (stopRunButton)
            stopRunButton.GetComponentInChildren<TMP_Text>(true).text = practice ? "End Test" : "Restart Level";
        game.Fire(game.launcher.AimDirection);
    }

    public void StopRun()
    {
        if (!game || loading || game.State != GameState.Running) return;
        if (IsTestRun) game.EndTestRun();
        else Retry();
    }

    public void StepRails(float dt)
    {
        foreach (var rail in rails) rail.Step(dt);
    }

    public void FinishTest(bool cleared, int survivors, bool interrupted = false)
    {
        int bonus = cleared ? BrokenBlockReward() : 0;
        int remainingHealth = 0;
        foreach (var target in targets)
        {
            remainingHealth += target.health;
            target.RestoreHealth();
        }
        foreach (var rail in rails) rail.ResetTravel();
        foreach (var block in blocks) block.RestoreHealth();
        IsTestRun = false;
        if (!levelHint) return;
        if (interrupted) levelHint.text = setupHint;
        else if (cleared && bonus > 0) levelHint.text = $"Test cleared · {survivors} balls left · +${bonus} in gold on launch";
        else levelHint.text = cleared ? $"Test cleared · {survivors} balls left" : $"Test finished · {remainingHealth} target HP left";
    }

    int BrokenBlockReward()
    {
        int reward = 0;
        foreach (var block in blocks)
            if (block.Destroyed) reward += block.cashReward;
        return reward;
    }

    public string Clear(int survivors)
    {
        carried = survivors;
        int bonus = BrokenBlockReward();
        Money += clearReward + bonus;
        if (goals) goals.OnClear(survivors);
        string reward = bonus > 0 ? $"+${clearReward} clear   +${bonus} gold" : $"+${clearReward} reward";
        return $"Level clear!\n{carried} balls saved    {reward}";
    }

    public void RefreshHUD()
    {
        if (!game || !game.launcher || targets.Length == 0) return;
        bool editing = CanEdit;
        toolbar.SetActive(editing);
        if (stopRunButton) stopRunButton.gameObject.SetActive(!loading && game.State == GameState.Running);
        buyButton.interactable = editing && Money >= gatePrice;
        launchButton.interactable = editing && entry.balls > 0;
        if (testButton) testButton.interactable = launchButton.interactable;
        if (buyFireGateButton) buyFireGateButton.interactable = editing && fireGateTemplate && Money >= fireGatePrice;
        if (buySplitterButton) buySplitterButton.interactable = editing && splitterTemplate && Money >= splitterPrice;
        int count = editing ? entry.balls : game.State == GameState.Won ? carried : game.RemainingBalls;
        game.ballsText.SetText("{0}", count);
        game.shotsText.SetText("${0}", Money);
        if (game.State == GameState.Lost && !failReported)
        {
            failReported = true;
            if (goals) goals.OnFail();
        }
        bool last = standalone || endsCampaign || entry.scene + 1 >= SceneManager.sceneCountInBuildSettings;
        if (game.State == GameState.Won) game.nextButton.gameObject.SetActive(last || carried > 0);
        replayRunButton.gameObject.SetActive(!standalone && entry.scene > 0 && (game.State == GameState.Lost || game.State == GameState.Won && !last));
        if (game.State == GameState.Won && carried == 0 && !last)
            game.resultText.text = "Level clear!  No balls left to carry.\nRetry to bring balls forward.";
    }

    public void Retry()
    {
        if (!game || game.State == GameState.Aiming || IsTestRun) return;
        Retrying = true;
        Load(entry);
    }

    public void Advance()
    {
        if (game.State != GameState.Won) return;
        if (standalone) { Retry(); return; }
        int next = entry.scene + 1;
        if (endsCampaign || next >= SceneManager.sceneCountInBuildSettings) { RestartRun(); return; }
        if (carried > 0)
        {
            Retrying = false;
            Load(new Entry { scene = next, balls = carried, money = Money });
        }
    }

    public void RestartRun()
    {
        if (!game || (game.State != GameState.Won && game.State != GameState.Lost)) return;
        if (loading) return;
        loading = true;
        pending = null;
        Retrying = false;
        SceneManager.LoadScene(0);
    }

    void Load(Entry next)
    {
        if (loading) return;
        loading = true;
        game.enabled = false;
        pending = next;
#if UNITY_EDITOR
        if (next.scene < 0)
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(gameObject.scene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif
        SceneManager.LoadScene(next.scene);
    }
}