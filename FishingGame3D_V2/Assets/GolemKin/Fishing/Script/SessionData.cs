using System;

[Serializable]
public class SessionData
{
    public DateTime sessionDate;
    public int fishCaught;
    public int linesBroken;
    public int fishMissed;
    public int reelPresses;
    public float sessionDuration;

    public SessionData()
    {
        sessionDate = DateTime.Now;
        fishCaught = 0;
        linesBroken = 0;
        fishMissed = 0;
        reelPresses = 0;
        sessionDuration = 0f;
    }
}
