using System;
using UnityEngine;

public class GoalManager : MonoBehaviour
{
    public static GoalManager Instance { get; private set; }

    [SerializeField] private int dailyGoal = 5;

    private int fishCaughtToday = 0;
    private bool isGoalComplete = false;

    public event Action OnGoalComplete;
    public event Action OnFishCaught;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RecordFishCaught()
    {
        if (isGoalComplete) return;

        fishCaughtToday++;
        OnFishCaught?.Invoke();

        if (fishCaughtToday >= dailyGoal)
        {
            isGoalComplete = true;
            OnGoalComplete?.Invoke();
        }
    }

    public void ResetDaily()
    {
        fishCaughtToday = 0;
        isGoalComplete = false;
    }

    public int GetProgress() => fishCaughtToday;
    public int GetGoal() => dailyGoal;
}
