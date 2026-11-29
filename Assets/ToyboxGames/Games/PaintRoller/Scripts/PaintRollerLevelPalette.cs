using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Gives each level its own board and HUD palette. Levels 0-15 and 16-29 use
/// different maze sizes, and sharing one blue/white palette made them all look
/// identical. Applied after the scene theme, on every level load.
/// </summary>
public static class PaintRollerLevelPalette
{
    private struct Palette
    {
        public Color Wall, Road, Paint, Background, Bar, Fill, Deep;

        public Palette(string wall, string road, string paint, string background,
            string bar, string fill, string deep)
        {
            Wall = Hex(wall); Road = Hex(road); Paint = Hex(paint);
            Background = Hex(background); Bar = Hex(bar); Fill = Hex(fill); Deep = Hex(deep);
        }
    }

    private static Color Hex(string value)
    {
        Color c;
        return ColorUtility.TryParseHtmlString(value, out c) ? c : Color.white;
    }

    // Eight distinct schemes, cycled across the 30 levels.
    private static readonly Palette[] Palettes =
    {
        new Palette("#8C9EFF", "#FFE9D6", "#FF5FA2", "#B6F5E2", "#FF6B6B", "#FFD166", "#2B1B3D"), // Coral Sky
        new Palette("#7FD8FF", "#EFFCFF", "#2C97D6", "#D8F6FF", "#2C97D6", "#7FD8FF", "#123047"), // Ocean
        new Palette("#9BE3B4", "#F3FFF3", "#34B37A", "#D9F7DE", "#34B37A", "#A8E86E", "#173A2A"), // Meadow
        new Palette("#FFB39B", "#FFF3E8", "#FF7043", "#FFE0C7", "#FF7043", "#FFC24B", "#4A2318"), // Sunset
        new Palette("#C9B3FF", "#FBF6FF", "#8E5BD6", "#ECE1FF", "#8E5BD6", "#E0A3FF", "#2E1B45"), // Lilac
        new Palette("#FFB6C8", "#FFF0F4", "#E05178", "#FFE1E9", "#E05178", "#FF9EB5", "#4A1F2E"), // Rose
        new Palette("#8FE6E0", "#ECFFFD", "#17A2A2", "#D6FAF5", "#17A2A2", "#7FE0D4", "#123B3B"), // Aqua
        new Palette("#FFD79B", "#FFFAEF", "#E08A2E", "#FFF0D2", "#E08A2E", "#FFD166", "#453015"), // Gold
    };

    private const string Bar = "[INTERFACE]/[UI_CANVAS]/UI_Menu/Header/LevelBar/";

    internal static void Apply()
    {
        var gm = GM_Roller_Splat.Instance;
        if (gm == null) return;

        Palette p = Palettes[((gm._currentLevel % Palettes.Length) + Palettes.Length) % Palettes.Length];

        var player = GameObject.Find("Player");

        // Wall tiles blend toward the palette's deep tone so they read as solid
        // barriers. The road tiles stay light - only the walls get darker.
        Color wallShade = Color.Lerp(p.Wall, p.Deep, 0.62f);
        Color wallTopShade = Color.Lerp(p.Wall, p.Deep, 0.45f);

        // Board tiles. Renderer.material instantiates per renderer, so the
        // project's material assets are never modified.
        foreach (var renderer in Object.FindObjectsOfType<Renderer>())
        {
            if (renderer == null) continue;
            string name = renderer.gameObject.name;
            if (name.StartsWith("Wall"))
                renderer.material.color = name.Contains("Component") ? wallShade : wallTopShade;
            else if (name.StartsWith("Road Tile"))
                renderer.material.color = p.Road;
            else if (player != null && renderer.transform.IsChildOf(player.transform))
                renderer.material.color = renderer.gameObject.name.StartsWith("Cube.001") ? p.Fill : p.Paint;
        }

        var levelManager = Object.FindObjectOfType<LevelManager>();
        if (levelManager != null) levelManager.paintColor = p.Paint;

        var camera = Camera.main;
        if (camera != null)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = p.Background;
        }

        // Progress bar ("slider") follows the same per-level palette.
        for (int i = 1; i <= 3; i++) Tint(Bar + "Progress_Fill_Bar/BG_Progress/Progress_Component_" + i, p.Bar);
        for (int i = 1; i <= 2; i++) Tint(Bar + "BG_Fill_Component/BG_Fill_" + i, p.Deep);
        Tint(Bar + "BG_Fill/Fill_1", p.Fill);

        var outline = GameObject.Find(Bar + "BG_Fill/Fill_1");
        if (outline != null)
        {
            var o = outline.GetComponent<Outline>();
            if (o != null) o.effectColor = p.Bar;
        }

        // Keep both numerals light - the dark "Deep" tone is for the empty
        // track only, and would make the current level invisible on the badge.
        Text(Bar + "Number_Levels/Current_Level_Number_Text", new Color32(255, 247, 237, 255));
        Text(Bar + "Number_Levels/Next_Level_Number_Text", p.Fill);
    }

    private static void Tint(string path, Color color)
    {
        var go = GameObject.Find(path);
        if (go == null) return;
        var image = go.GetComponent<Image>();
        if (image != null) image.color = color;
    }

    private static void Text(string path, Color color)
    {
        var go = GameObject.Find(path);
        if (go == null) return;
        var text = go.GetComponent<TMP_Text>();
        if (text != null) text.color = color;
    }
}
