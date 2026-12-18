using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("Progress UI")]
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Goal Complete Panel")]
    [SerializeField] private GameObject goalCompletePanel;
    [SerializeField] private TextMeshProUGUI goalCompleteText;
    [SerializeField] private Button playAgainButton;
    [SerializeField] private Button quitButton;

    public bool isPlaying = false;
    private float elapsedTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (goalCompletePanel != null)
            goalCompletePanel.SetActive(false);
    }

    private void Start()
    {
        if (GoalManager.Instance != null)
        {
            GoalManager.Instance.OnFishCaught += HandleFishCaught;
            GoalManager.Instance.OnGoalComplete += HandleGoalComplete;
        }

        if (playAgainButton != null) playAgainButton.onClick.AddListener(OnPlayAgainClicked);
        if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);
    }

    private void OnDisable()
    {
        if (GoalManager.Instance != null)
        {
            GoalManager.Instance.OnFishCaught -= HandleFishCaught;
            GoalManager.Instance.OnGoalComplete -= HandleGoalComplete;
        }
    }

    private void Update()
    {
        if (!isPlaying) return;

        elapsedTime += Time.deltaTime;
        TimeSpan t = TimeSpan.FromSeconds(elapsedTime);
        if (timerText != null)
            timerText.text = string.Format("⏱️ {0:D2}:{1:D2}", t.Minutes, t.Seconds);
    }

    public void StartSession()
    {
        isPlaying = true;
        elapsedTime = 0f;
        if (GoalManager.Instance != null)
            UpdateProgress(GoalManager.Instance.GetProgress(), GoalManager.Instance.GetGoal());
    }

    public void UpdateProgress(int current, int goal)
    {
        if (progressText != null)
            progressText.text = $"🐟 Fish: {current}/{goal}";
    }

    private void HandleFishCaught()
    {
        if (GoalManager.Instance != null)
            UpdateProgress(GoalManager.Instance.GetProgress(), GoalManager.Instance.GetGoal());
    }

    private void HandleGoalComplete()
    {
        isPlaying = false;
        ShowGoalComplete(
            GoalManager.Instance.GetProgress(),
            StatsManager.Instance != null ? StatsManager.Instance.GetReelPresses() : 0,
            elapsedTime
        );
    }

    public void ShowGoalComplete(int fishCaught, int reelPresses, float duration)
    {
        if (goalCompletePanel != null)
            goalCompletePanel.SetActive(true);

        TimeSpan t = TimeSpan.FromSeconds(duration);
        if (goalCompleteText != null)
            goalCompleteText.text =
                $"🎉 Well Done!\n" +
                $"Fish Caught: {fishCaught}\n" +
                $"Time: {t.Minutes:D2}:{t.Seconds:D2} min";
    }

    public void OnPlayAgainClicked()
    {
        if (goalCompletePanel != null)
            goalCompletePanel.SetActive(false);

        GoalManager.Instance?.ResetDaily();
        elapsedTime = 0f;
        isPlaying = false;
        if (GoalManager.Instance != null)
            UpdateProgress(0, GoalManager.Instance.GetGoal());
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
