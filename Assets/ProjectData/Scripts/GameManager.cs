using System.Collections;
using UnityEngine;

public enum GameState { Idle, Playing, Ending, LevelComplete }

public class GameManager : MonoBehaviour
{
    public const int PointsPerFlip = 100;
    public const int BonusPerSecond = 10;

    [SerializeField] bool enableLog;

    [Header("Config (Level 1 = index 0, Level 2 = index 1 ...)")]
    [SerializeField] LevelConfig[] levels;

    [Header("Refs")]
    [SerializeField] Camera cam;
    [SerializeField] Target target;
    [SerializeField] HUDController hud;
    [SerializeField] FeedbackFX fx;
    [SerializeField] LevelCompleteScreen completeScreen;
    [SerializeField] GameObject pressSpacePrompt;   // "PRESS SPACE TO START"

    public GameState State { get; private set; }

    LevelConfig Level => levels[levelIndex];                 // only Level 1 is playable

    private bool lastCompleted;
    private int levelIndex;

    int flips, score;
    float timeLeft;

    void Start()
    {
        Debug.unityLogger.logEnabled = enableLog;
        Application.targetFrameRate = 60;
        EnterIdle();
    }

    void Update()
    {
        switch (State)
        {
            case GameState.Idle:
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    levelIndex = 0;          
                    StartLevel();
                }
                break;
            case GameState.Playing:
                TickTimer();
                if (State == GameState.Playing && Input.GetMouseButtonDown(0)) HandleClick();
                break;

            case GameState.LevelComplete:
                if (completeScreen.CanSkip && Input.GetKeyDown(KeyCode.Space))
                {
                    if (lastCompleted)
                        levelIndex = (levelIndex + 1 < levels.Length) ? levelIndex + 1 : 0; 

                    StartLevel();
                }
                break;
        }
    }

    void EnterIdle()
    {
        State = GameState.Idle;
        hud.Hide();
        completeScreen.Hide();
        pressSpacePrompt.SetActive(true);
    }

    void StartLevel()
    {
        pressSpacePrompt.SetActive(false);
        completeScreen.Hide();

        flips = 0;
        score = 0;
        timeLeft = Level.timeLimit;

        hud.Setup(Level.levelNumber, 5, Level.flipsNeeded, Level.timeLimit);
        hud.Show();
        target.Setup(Level);

        State = GameState.Playing;
    }

    void TickTimer()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            hud.SetTimer(0f, Level.timeLimit);
            BeginEnding(false);
            return;
        }
        hud.SetTimer(timeLeft, Level.timeLimit);
    }

    void HandleClick()
    {
        // target is mid-respawn: ignore the click, don't count a miss
        if (!target.IsHittable) return;

        Vector2 world = cam.ScreenToWorldPoint(Input.mousePosition);
        if (target.IsHit(world)) OnHit(); else OnMiss(world);
    }

    void OnHit()
    {
        flips++;
        score += PointsPerFlip;

        hud.SetFlips(flips, Level.flipsNeeded);
        hud.SetScore(score);
        fx.Hit(target.Position, PointsPerFlip);

        if (flips >= Level.flipsNeeded) BeginEnding(true);
        else target.Respawn();
    }

    void OnMiss(Vector2 world) => fx.Miss(world);   // no penalty, timer keeps running

    void BeginEnding(bool completed)
    {
        lastCompleted = completed;    
        State = GameState.Ending;
        target.Freeze();
        StartCoroutine(EndRoutine(completed));
    }

    IEnumerator EndRoutine(bool completed)
    {
        yield return new WaitForSeconds(completed ? 1f : 0.5f);

        LevelConfig finishedLevel = Level;
        int finishedLevelIndex = levelIndex;

        int bonus = completed
            ? Mathf.FloorToInt(timeLeft) * BonusPerSecond
            : 0;

        score += bonus;

        hud.Hide();
        target.Hide();

        int secondsLeft = completed
            ? Mathf.FloorToInt(timeLeft)
            : 0;

        int nextIndex = Mathf.Min(finishedLevelIndex + 1, levels.Length - 1); // returning last level if all completed..
        LevelConfig nextLevel = levels[nextIndex];

        completeScreen.Show(
            flips,
            finishedLevel.flipsNeeded,
            flips * PointsPerFlip,
            bonus,
            secondsLeft,
            finishedLevelIndex,
            nextLevel
        );

        State = GameState.LevelComplete;
    }
}