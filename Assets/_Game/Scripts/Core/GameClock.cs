using UnityEngine;

// pause and hit stop both go through here
public static class GameClock
{
    private static bool paused;
    private static bool hitStop;

    public static bool IsPaused => paused;

    public static void SetPaused(bool value)
    {
        paused = value;
        Apply();
    }

    public static void SetHitStop(bool value)
    {
        hitStop = value;
        Apply();
    }

    public static void Reset()
    {
        paused = false;
        hitStop = false;
        Apply();
    }

    private static void Apply()
    {
        Time.timeScale = paused ? 0f : hitStop ? 0.02f : 1f;
    }
}
