using UnityEngine;

/// <summary>
/// Levels 0-15 use 9x10 tile mazes while levels 16-29 use 12x13 mazes. The
/// camera was authored for the smaller size, so later levels overflow the
/// portrait view. Scaling the camera position by the maze size keeps the board
/// centred (the camera always looks at the origin) and fits every level.
/// </summary>
public class PaintRollerCameraFit : MonoBehaviour
{
    // Authored framing for the 9x10 levels at 9:16.
    private static readonly Vector3 BasePosition = new Vector3(0f, 4.54f, -2.19f);

    private Camera _camera;
    private LevelManager _levelManager;

    internal static void Install()
    {
        if (FindObjectOfType<GM_Roller_Splat>() == null) return;
        if (FindObjectOfType<PaintRollerCameraFit>() != null) return;

        new GameObject("PaintRollerCameraFit").AddComponent<PaintRollerCameraFit>();
    }

    private void Start()
    {
        _camera = Camera.main;
        _levelManager = FindObjectOfType<LevelManager>();
        Apply();
    }

    private void LateUpdate()
    {
        Apply();
    }

    private void Apply()
    {
        if (_camera == null || _levelManager == null || GM_Roller_Splat.Instance == null) return;

        var texture = CurrentLevelTexture();
        if (texture == null) return;

        float factor = Mathf.Max(texture.width / 9f, texture.height / 10f) * 1.06f;
        var target = BasePosition * factor;
        if ((_camera.transform.position - target).sqrMagnitude > 0.0001f)
            _camera.transform.position = target;
    }

    private Texture2D CurrentLevelTexture()
    {
        var field = typeof(LevelManager).GetField("_levelTexture",
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Public);
        if (field == null) return null;

        var textures = field.GetValue(_levelManager) as Texture2D[];
        if (textures == null) return null;

        int index = GM_Roller_Splat.Instance._currentLevel;
        if (index < 0 || index >= textures.Length) return null;
        return textures[index];
    }
}
