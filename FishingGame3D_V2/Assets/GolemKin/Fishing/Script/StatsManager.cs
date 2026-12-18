using System;
using System.IO;
using System.Text;
using UnityEngine;

public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance { get; private set; }

    private SessionData currentSession;
    private string csvPath;
    private float sessionStartTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        csvPath = Path.Combine(Application.persistentDataPath, "fishing_stats.csv");
        EnsureCSVExists();
    }

    private void EnsureCSVExists()
    {
        if (!File.Exists(csvPath))
        {
            string header = "Date,Time,FishCaught,LinesBroken,FishMissed,ReelPresses,DurationSeconds\n";
            File.WriteAllText(csvPath, header, Encoding.UTF8);
        }
    }

    public void StartSession()
    {
        currentSession = new SessionData();
        sessionStartTime = Time.time;
    }

    public void EndSession()
    {
        if (currentSession == null) return;

        currentSession.sessionDuration = Time.time - sessionStartTime;
        AppendSessionToCSV(currentSession);
        currentSession = null;
    }

    public void RecordFishCaught()
    {
        if (currentSession != null) currentSession.fishCaught++;
    }

    public void RecordLineBroken()
    {
        if (currentSession != null) currentSession.linesBroken++;
    }

    public void RecordFishMissed()
    {
        if (currentSession != null) currentSession.fishMissed++;
    }

    public void RecordReelPress()
    {
        if (currentSession != null) currentSession.reelPresses++;
    }

    private void AppendSessionToCSV(SessionData session)
    {
        try
        {
            string line = string.Format("{0},{1},{2},{3},{4},{5},{6}\n",
                session.sessionDate.ToString("yyyy-MM-dd"),
                session.sessionDate.ToString("HH:mm:ss"),
                session.fishCaught,
                session.linesBroken,
                session.fishMissed,
                session.reelPresses,
                Mathf.RoundToInt(session.sessionDuration));

            File.AppendAllText(csvPath, line, Encoding.UTF8);
            Debug.Log($"Session saved to: {csvPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save session: {e.Message}");
        }
    }

    public int GetReelPresses() => currentSession?.reelPresses ?? 0;

    public string GetCSVPath()
    {
        return csvPath;
    }
}
