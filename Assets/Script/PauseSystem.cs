using System;
using UnityEngine;

/// <summary>
/// Static pause system. No scene object needed.
/// Anything can react by subscribing to the events:
///
///     void OnEnable()  { PauseSystem.OnPauseChanged += HandlePause; }
///     void OnDisable() { PauseSystem.OnPauseChanged -= HandlePause; }
///     void HandlePause(bool paused) { pauseMenu.SetActive(paused); }
///
/// Always unsubscribe in OnDisable/OnDestroy, since the events are static.
/// </summary>
public static class PauseSystem
{
    /// <summary>Fires on any change. True = paused, false = resumed.</summary>
    public static event Action<bool> OnPauseChanged;

    /// <summary>Fires only when the game becomes paused.</summary>
    public static event Action OnPaused;

    /// <summary>Fires only when the game resumes.</summary>
    public static event Action OnResumed;

    public static bool IsPaused { get; private set; }

    /// <summary>If true, Time.timeScale is set to 0 while paused.</summary>
    public static bool FreezeTime = true;

    /// <summary>If true, audio is paused too (AudioListener.pause).</summary>
    public static bool PauseAudio = false;

    private static float timeScaleBeforePause = 1f;

    public static void Pause()
    {
        if (IsPaused) return;
        IsPaused = true;

        if (FreezeTime)
        {
            timeScaleBeforePause = Time.timeScale;
            Time.timeScale = 0f;
        }
        if (PauseAudio) AudioListener.pause = true;

        OnPaused?.Invoke();
        OnPauseChanged?.Invoke(true);
    }

    public static void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;

        if (FreezeTime) Time.timeScale = timeScaleBeforePause;
        if (PauseAudio) AudioListener.pause = false;

        OnResumed?.Invoke();
        OnPauseChanged?.Invoke(false);
    }

    public static void Toggle()
    {
        if (IsPaused) Resume(); else Pause();
    }

    public static void Lock_Cursor()
    {
        Cursor.lockState=CursorLockMode.Locked;
        Cursor.visible=false;
    }

    public static void Free_Cursor()
    {
        Cursor.lockState=CursorLockMode.None;
        Cursor.visible=true;
    }


    public static void SetPaused(bool paused)
    {
        if (paused) Pause(); else Resume();
    }

    // Resets static state on entering play mode (needed when
    // "Enter Play Mode Options > Reload Domain" is disabled).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        IsPaused = false;
        timeScaleBeforePause = 1f;
        OnPauseChanged = null;
        OnPaused = null;
        OnResumed = null;
    }
}
