using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// RuntimeInitializeOnLoadMethod only fires on the first scene load, but Paint
/// Roller restarts the same scene on every completed level. This bootstrap
/// re-applies the theme and re-installs the level card / settings fix after
/// EVERY scene load, so the complete presentation is identical on all 30 levels.
/// </summary>
public static class PaintRollerRuntimeBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Object.FindObjectOfType<GM_Roller_Splat>() == null) return;

        PaintRollerOverlayTheme.Apply();
        PaintRollerLighting.Apply();
        PaintRollerLevelPalette.Apply();
        PaintRollerLevelCard.Install();
        PaintRollerSettingsPanelFix.Install();
        PaintRollerCameraFit.Install();
    }
}
