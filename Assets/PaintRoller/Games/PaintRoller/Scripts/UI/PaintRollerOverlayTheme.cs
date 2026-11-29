using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Applies the "Sunset Paint" palette to Paint Roller's in-level HUD, settings
/// overlay and end overlay. Runs automatically in the Paint Roller scenes;
/// only visuals change - buttons, listeners, animators and save logic are intact.
/// </summary>
public static class PaintRollerOverlayTheme
{
    private static readonly Color Plum = new Color32(43, 27, 61, 255);
    private static readonly Color PlumInner = new Color32(72, 42, 92, 255);
    private static readonly Color Cream = new Color32(255, 247, 237, 255);
    private static readonly Color Coral = new Color32(255, 107, 107, 255);
    private static readonly Color Amber = new Color32(255, 209, 102, 255);
    private static readonly Color Teal = new Color32(78, 205, 196, 255);
    private static readonly Color Outline = new Color32(38, 20, 52, 255);
    private static readonly Color Shadow = new Color32(28, 14, 42, 220);

    private const string Prefix = "[INTERFACE]/[UI_CANVAS]/UI_Menu/";

    internal static void Apply()
    {
        // The active scene can still be the previous one during AfterSceneLoad,
        // so detect the game by its manager component instead of by scene name.
        if (UnityEngine.Object.FindObjectOfType<GM_Roller_Splat>() == null) return;

        ThemeHud();
        ThemeSettings();
        ThemeEndPanel();
        ThemeWinText();
        ThemeFade();
    }

    // ------------------------------------------------------------- HUD

    private static void ThemeHud()
    {
        const string bar = Prefix + "Header/LevelBar/";

        // The legacy HUD was authored for a landscape-sized canvas: the level bar
        // occupied only ~50% of the width and the settings button was a 49x132
        // strip. Resize both for a 720x1280 portrait canvas.
        var levelBar = Find(bar.TrimEnd('/'));
        if (levelBar != null)
        {
            var r = levelBar.GetComponent<RectTransform>();
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
            r.sizeDelta = new Vector2(640f, 150f);
            r.anchoredPosition = Vector2.zero;
        }

        var settings = Find(Prefix + "Body/Button_Settings");
        if (settings != null)
        {
            var r = settings.GetComponent<RectTransform>();
            r.anchorMin = r.anchorMax = new Vector2(1f, 1f);
            r.sizeDelta = new Vector2(68f, 68f);
            r.anchoredPosition = new Vector2(-72f, -36f);
            foreach (var icon in settings.GetComponentsInChildren<RectTransform>(true))
            {
                if (icon.gameObject == settings) continue;
                // Legacy icon uses stretched anchors; a point anchor keeps it
                // centred and inside the button instead of overflowing it.
                icon.anchorMin = icon.anchorMax = new Vector2(0.5f, 0.5f);
                icon.anchoredPosition = Vector2.zero;
                icon.sizeDelta = new Vector2(38f, 38f);
            }
        }

        for (int i = 1; i <= 3; i++) TintPath(bar + "Progress_Fill_Bar/BG_Progress/Progress_Component_" + i, Coral, 0f, 0f);
        for (int i = 1; i <= 2; i++) TintPath(bar + "BG_Fill_Component/BG_Fill_" + i, PlumInner, 0f, 0f);

        var fill = Find(bar + "BG_Fill/Fill_1");
        if (fill != null) { Tint(fill, Amber, 0f, 0f); AddOutline(fill, Coral, 3f, -4f); }

        ThemeText(bar + "Number_Levels/Current_Level_Number_Text", Cream, 0f);
        ThemeText(bar + "Number_Levels/Next_Level_Number_Text", Amber, 0f);
    }

    // ------------------------------------------------------------- settings overlay

    private static void ThemeSettings()
    {
        // The legacy scene authors this as a narrow left drawer; re-anchor the
        // host to a centred card while leaving its Animator (open/close) intact.
        var host = Find(Prefix + "Body/Panel_Menu");
        if (host != null)
        {
            var hostRect = host.GetComponent<RectTransform>();
            hostRect.anchorMin = hostRect.anchorMax = new Vector2(0.5f, 0.5f);
            hostRect.sizeDelta = new Vector2(620f, 900f);
            hostRect.anchoredPosition = Vector2.zero;
        }

        const string panel = Prefix + "Body/Panel_Menu/GB_Panel/";

        TintPath(panel.TrimEnd('/'), Cream, 6f, -9f);
        AddOutline(Find(panel.TrimEnd('/')), Coral, 4f, -5f);
        TintPath(panel + "Panel_Levels", new Color32(255, 240, 228, 210), 0f, 0f);

        ThemeText(panel + "Panel_Levels/Text_Levels", Plum, 0f);
        ThemeText(panel + "Panel_Levels/Text_Current&MaxLevels", CoralDark(), 0f);

        // Stretch the three actions across the centred card instead of leaving
        // them as a narrow column on the left.
        CenterBar(panel + "Button_Sound", 0.48f, 0.62f);
        CenterBar(panel + "Button_Rstart", 0.30f, 0.44f);
        CenterBar(panel + "Button_Exit_This_Game", 0.12f, 0.26f);

        ThemeButton(panel + "Button_Sound", Amber, Plum, Plum);
        ThemeButton(panel + "Button_Rstart", Teal, Plum, Plum);
        ThemeButton(panel + "Button_Exit_This_Game", Coral, Cream, Cream);
        ThemeButton(Prefix + "Body/Button_Settings", Coral, Cream, Plum);

        // Legacy icons use stretched anchors, so the wide portrait buttons
        // distort them. Pin each icon to a centred square and keep its aspect.
        FitIcon(panel + "Button_Sound", 60f);
        FitIcon(panel + "Button_Rstart", 60f);
        FitIcon(panel + "Button_Exit_This_Game", 60f);
        FitIcon(panel + "Button_Close_Settings_Panel", 36f);
        FitIcon(Prefix + "Body/Button_Settings", 38f);

        // Close button becomes a round amber badge with a plum X.
        var close = Find(panel + "Button_Close_Settings_Panel");
        if (close != null)
        {
            var r = close.GetComponent<RectTransform>();
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.045f);
            r.sizeDelta = new Vector2(76f, 76f);
            r.anchoredPosition = Vector2.zero;
            Tint(close, Amber, 4f, -6f);
            AddOutline(close, Plum, 3f, -4f);
            foreach (var icon in close.GetComponentsInChildren<Image>(true))
                if (icon.gameObject != close) icon.color = Plum;
        }
    }

    // ------------------------------------------------------------- end overlay

    private static void ThemeEndPanel()
    {
        const string end = Prefix + "Panel_NotMoreLevels/";

        var bg = Find(end + "BG_Panel");
        if (bg != null)
        {
            var img = bg.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = RoundedSprite();
                img.type = Image.Type.Sliced;
                img.color = Cream;
            }
            var r = bg.GetComponent<RectTransform>();
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(620f, 700f);
            r.anchoredPosition = Vector2.zero;
            Tint(bg, Cream, 6f, -9f);
            AddOutline(bg, Coral, 4f, -5f);
        }

        var swadow = Find(end + "BG_Panel/Swadow");
        if (swadow != null)
        {
            var shadowImg = swadow.GetComponent<Image>();
            if (shadowImg != null) shadowImg.color = new Color(0f, 0f, 0f, 0f);
        }

        var title = Find(end + "BG_Panel/Text_NotMoreLevels");
        if (title != null)
        {
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = titleRect.anchorMax = new Vector2(0.5f, 0.5f);
            titleRect.sizeDelta = new Vector2(560f, 220f);
            titleRect.anchoredPosition = new Vector2(0f, 190f);
            var tmp = title.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.enableAutoSizing = false;
                tmp.fontSize = 56f;
                tmp.enableWordWrapping = true;
            }
        }
        ThemeText(end + "BG_Panel/Text_NotMoreLevels", Plum, 0f);

        CenterBar(end + "Button_Exit_To_Menu", 0.38f, 0.52f);
        CenterBar(end + "Button_Start_Over", 0.22f, 0.36f);
        ThemeButton(end + "Button_Exit_To_Menu", Coral, Cream, Cream);
        ThemeButton(end + "Button_Start_Over", Amber, Plum, Plum);

        // Auto-sized legacy labels were ~80px and overflowed the buttons.
        foreach (var path in new[] { end + "Button_Exit_To_Menu", end + "Button_Start_Over" })
        {
            var btn = Find(path);
            if (btn == null) continue;
            foreach (var label in btn.GetComponentsInChildren<TMP_Text>(true))
            {
                label.enableAutoSizing = false;
                label.fontSize = 40f;
                label.enableWordWrapping = false;
            }
        }
    }

    // ------------------------------------------------------------- win banner

    private static void ThemeWinText()
    {
        var go = Find(Prefix + "Body/Win_Level_Text");
        if (go == null) return;

        // The old giant "Win this Game" text is replaced by a compact,
        // readable banner; the detailed level card is drawn by PaintRollerLevelCard.
        var localize = go.GetComponent("Localize") as Behaviour;
        if (localize != null) localize.enabled = false;

        var text = go.GetComponent<TMP_Text>();
        if (text != null)
        {
            text.text = "LEVEL CLEARED!";
            text.color = Amber;
            text.fontSize = 58f;
            text.enableAutoSizing = false;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = FontStyles.Bold;
        }

        var r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.sizeDelta = new Vector2(620f, 100f);
        r.anchoredPosition = new Vector2(0f, 250f);
    }

    private static void ThemeFade()
    {
        var fade = Find(Prefix + "FadePanel");
        if (fade == null) return;
        var img = fade.GetComponent<Image>();
        if (img != null) img.color = new Color32(43, 27, 61, 255);
    }

    // ------------------------------------------------------------- helpers

    private static Color CoralDark() { return new Color32(214, 74, 84, 255); }

    private static Sprite RoundedSprite()
    {
        const int size = 64;
        const float radius = 16f;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "PanelRounded" };
        var px = new Color32[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + 0.5f - half) - (half - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y + 0.5f - half) - (half - radius), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                byte a = (byte)(Mathf.Clamp01(radius - d + 0.5f) * 255f);
                px[y * size + x] = new Color32(255, 255, 255, a);
            }
        tex.SetPixels32(px);
        tex.Apply();
        var border = new Vector4(radius, radius, radius, radius);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
    }

    private static GameObject Find(string path) { return GameObject.Find(path); }

    private static void TintPath(string path, Color color, float shadowX, float shadowY)
    {
        var go = Find(path);
        if (go != null) Tint(go, color, shadowX, shadowY);
    }

    private static void Tint(GameObject go, Color color, float shadowX, float shadowY)
    {
        var img = go.GetComponent<Image>();
        if (img == null) return;
        img.color = color;

        var shadow = go.GetComponent<Shadow>();
        if (shadow != null)
        {
            shadow.effectColor = Shadow;
            shadow.effectDistance = new Vector2(shadowX, shadowY);
            shadow.useGraphicAlpha = true;
        }
    }

    private static void AddOutline(GameObject go, Color color, float x, float y)
    {
        if (go == null) return;
        var outline = go.GetComponent<Outline>();
        if (outline == null) outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(x, y);
        outline.useGraphicAlpha = true;
    }

    private static void CenterBar(string path, float bottom, float top)
    {
        var go = Find(path);
        if (go == null) return;
        var r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0.12f, bottom);
        r.anchorMax = new Vector2(0.88f, top);
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    private static void FitIcon(string buttonPath, float size)
    {
        var go = Find(buttonPath);
        if (go == null) return;
        foreach (var icon in go.GetComponentsInChildren<RectTransform>(true))
        {
            if (icon.gameObject == go) continue;
            icon.anchorMin = icon.anchorMax = new Vector2(0.5f, 0.5f);
            icon.anchoredPosition = Vector2.zero;
            icon.sizeDelta = new Vector2(size, size);
            var img = icon.GetComponent<Image>();
            if (img != null) img.preserveAspect = true;
        }
    }

    private static void ThemeButton(string path, Color fill, Color labelColor, Color iconColor)
    {
        var go = Find(path);
        if (go == null) return;

        Tint(go, fill, 5f, -8f);
        AddOutline(go, Outline, 4f, -5f);

        foreach (var icon in go.GetComponentsInChildren<Image>(true))
            if (icon.gameObject != go) icon.color = iconColor;
        foreach (var label in go.GetComponentsInChildren<TMP_Text>(true))
            label.color = labelColor;
    }

    private static void ThemeText(string path, Color color, float size)
    {
        var go = Find(path);
        if (go == null) return;
        var text = go.GetComponent<TMP_Text>();
        if (text == null) return;
        text.color = color;
        if (size > 0f)
        {
            text.enableAutoSizing = false;
            text.fontSize = size;
        }
        text.fontStyle = FontStyles.Bold;
    }
}

/// <summary>
/// The legacy settings drawer only slides its child a short distance, which
/// leaves part of the newly centred card visible while closed. Park the whole
/// host off-screen after the close animation, and bring it back on open.
/// </summary>
public class PaintRollerSettingsPanelFix : MonoBehaviour
{
    private RectTransform _host;
    private Animator _anim;
    private bool _movingOut;

    private const string Host = "[INTERFACE]/[UI_CANVAS]/UI_Menu/Body/Panel_Menu";

    internal static void Install()
    {
        if (UnityEngine.Object.FindObjectOfType<GM_Roller_Splat>() == null) return;
        if (GameObject.Find(Host) == null) return;
        if (FindObjectOfType<PaintRollerSettingsPanelFix>() != null) return;

        new GameObject("PaintRollerSettingsPanelFix").AddComponent<PaintRollerSettingsPanelFix>();
    }

    private void Start()
    {
        var go = GameObject.Find(Host);
        if (go == null) { enabled = false; return; }
        _host = go.GetComponent<RectTransform>();
        _anim = go.GetComponentInChildren<Animator>(true);
        _host.anchoredPosition = new Vector2(-1400f, 0f);
    }

    private void Update()
    {
        if (_host == null) return;
        bool open = _anim != null && _anim.GetBool(Dictionary.nameAnimClipSettingsRoll);

        if (open)
        {
            StopAllCoroutines();
            _movingOut = false;
            _host.anchoredPosition = Vector2.zero;
        }
        else if (!_movingOut && _host.anchoredPosition.x > -100f)
        {
            _movingOut = true;
            StartCoroutine(ParkOffscreen());
        }
    }

    private System.Collections.IEnumerator ParkOffscreen()
    {
        yield return new WaitForSecondsRealtime(0.4f);
        bool open = _anim != null && _anim.GetBool(Dictionary.nameAnimClipSettingsRoll);
        if (!open) _host.anchoredPosition = new Vector2(-1400f, 0f);
        _movingOut = false;
    }
}
