// FreezeState.cs
using UnityEngine;

public static class FreezeState
{
    public static bool TutorialActive = false;
    public static bool PauseActive = false;

    public static bool IsFrozen => TutorialActive || PauseActive;

    public static void UpdateTimeScale()
    {
        Time.timeScale = IsFrozen ? 0f : 1f;
    }
}