using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum GameState { Aiming, Running, Won, Lost }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Ball ballPrefab;
    public Launcher launcher;
    public PuzzleBoard puzzle;
    public int RemainingBalls => balls.Count + launcher.RemainingToFire;
    [Min(1)] public int shotsPerLevel = 3;
    public int maxBalls = 300;
    public int fastForwardSteps = 3;

    public TMP_Text ballsText;
    public TMP_Text shotsText;
    public TMP_Text resultText;
    public GameObject resultPanel;
    public Button nextButton;

    public GameState State { get; private set; } = GameState.Aiming;
    public int ShotsLeft { get; private set; }
    public bool FastForward { get; set; }

    readonly List<Ball> balls = new List<Ball>();
    readonly List<Ball> stepBuffer = new List<Ball>();
    bool goalReached;
    bool landedThisShot;
    Vector2 landingPoint;

    void Awake()
    {
        Instance = this;
        Physics2D.simulationMode = SimulationMode2D.Script;
        ShotsLeft = puzzle ? 1 : shotsPerLevel;
        if (resultPanel) resultPanel.SetActive(false);
    }

    void Start()
    {
        if (puzzle) puzzle.Begin(this);
        RefreshUI();
    }

    void FixedUpdate()
    {
        if (State != GameState.Running) return;
        float dt = Time.fixedDeltaTime;
        int steps = FastForward ? fastForwardSteps : 1;
        for (int i = 0; i < steps && State == GameState.Running; i++)
        {
            launcher.Tick(dt);
            Physics2D.Simulate(dt);
            if (State != GameState.Running) break;
            stepBuffer.Clear();
            stepBuffer.AddRange(balls);
            foreach (var b in stepBuffer) if (b) b.Step(dt);
            CheckEnd();
        }
        RefreshUI();
    }

    public bool Fire(Vector2 direction)
    {
        if (State != GameState.Aiming || ShotsLeft <= 0) return false;
        if (puzzle && launcher.ballCount <= 0) return false;
        if (puzzle) direction = puzzle.launchDirection;
        ShotsLeft--;
        landedThisShot = false;
        State = GameState.Running;
        launcher.Fire(direction);
        RefreshUI();
        return true;
    }

    public void SpawnBall(Vector3 position, Vector2 velocity, IEnumerable<Gate> inheritedGates)
    {
        if (State != GameState.Running || balls.Count >= maxBalls) return;
        Ball b = Instantiate(ballPrefab, position, Quaternion.identity);
        b.Init(velocity, inheritedGates);
        balls.Add(b);
    }

    public void UnregisterBall(Ball ball)
    {
        balls.Remove(ball);
    }

    public void TargetDestroyed()
    {
        if (State == GameState.Running && puzzle && puzzle.AllCleared)
        {
            State = GameState.Won;
            ShowResult(puzzle.Clear(RemainingBalls), true);
        }
    }

    public void ReachGoal()
    {
        goalReached = true;
    }

    public void ReportLanding(Vector2 point)
    {
        if (State != GameState.Running || landedThisShot) return;
        landedThisShot = true;
        landingPoint = point;
    }

    void CheckEnd()
    {
        if (goalReached)
        {
            Win();
            return;
        }
        if (launcher.Finished && balls.Count == 0)
        {
            if (ShotsLeft > 0)
            {
                State = GameState.Aiming;
                FastForward = false;
                if (landedThisShot) launcher.MoveTo(landingPoint.x);
                launcher.ShowIdle(true);
            }
            else
            {
                Lose();
            }
        }
    }

    void Win()
    {
        State = GameState.Won;
        int used = shotsPerLevel - ShotsLeft;
        ShowResult($"Level clear!\nShots used: {used} of {shotsPerLevel}", true);
    }

    void Lose()
    {
        State = GameState.Lost;
        if (puzzle)
        {
            ShowResult("Out of balls\nTry a different layout.", false);
            return;
        }
        ShowResult("Out of shots.\nTry a different angle.", false);
    }

    void ShowResult(string message, bool won)
    {
        if (resultPanel) resultPanel.SetActive(true);
        if (resultText) resultText.text = message;
        if (nextButton) nextButton.gameObject.SetActive(won);
        RefreshUI();
    }

    public void Retry()
    {
        if (puzzle)
        {
            if (State != GameState.Won && State != GameState.Lost) return;
            puzzle.Retry();
            return;
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        if (puzzle)
        {
            if (State == GameState.Won) puzzle.Advance();
            return;
        }
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next < SceneManager.sceneCountInBuildSettings) SceneManager.LoadScene(next);
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RefreshUI()
    {
        if (puzzle)
        {
            puzzle.RefreshHUD();
            return;
        }
        if (ballsText) ballsText.text = State == GameState.Running ? (balls.Count + launcher.RemainingToFire).ToString() : launcher.ballCount.ToString();
        if (shotsText) shotsText.text = ShotsLeft.ToString();
    }
}
