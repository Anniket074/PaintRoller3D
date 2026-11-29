using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Runtime-built main menu for Paint Roller 3D.
/// "Sunset Paint" theme: warm coral/amber over deep plum, with a friendly roller
/// mascot, paint-splatter backdrop and three polaroid swatch cards.
/// The same object also lives inside the all-in-one scene, where PLAY hides the
/// menu and resumes the game in place instead of loading another scene.
/// </summary>
public class PaintRollerMainMenu : MonoBehaviour
{
    private const float RefW = 720f;
    private const float RefH = 1280f;

    // Sunset Paint palette - deliberately warm, distinct from Number Drop's blue.
    private static readonly Color Coral = new Color32(255, 107, 107, 255);
    private static readonly Color CoralDark = new Color32(214, 74, 84, 255);
    private static readonly Color Amber = new Color32(255, 209, 102, 255);
    private static readonly Color Teal = new Color32(78, 205, 196, 255);
    private static readonly Color Cream = new Color32(255, 247, 237, 255);
    private static readonly Color Ink = new Color32(43, 27, 61, 255);
    private static readonly Color Plum = new Color32(72, 42, 92, 255);
    private static readonly Color Outline = new Color32(38, 20, 52, 255);
    private static readonly Color Shadow = new Color32(28, 14, 42, 220);

    private RectTransform _canvasRoot;
    private RectTransform _bgRoot;
    private RectTransform _content;
    private GameObject _helpPanel;
    private Sprite _round;
    private Sprite _circle;

    // Set by the restart handler so a reloaded all-in-one scene resumes gameplay.
    public static bool AutoStartAfterReload;

    private void Awake()
    {
        BuildSprites();
        BuildCanvas();
        BuildBackground();
        BuildMascot();
        BuildMainButtons();
        BuildPolaroids();
        BuildFooter();
        BuildHelpPanel();

        if (AutoStartAfterReload)
        {
            AutoStartAfterReload = false;
            StartGame();
        }
        else if (GameObject.Find("[GAME MANAGER]") != null)
        {
            // Menu and gameplay share one scene - pause the game behind the menu.
            Time.timeScale = 0f;
        }
    }

    // ------------------------------------------------------------------ sprites

    private void BuildSprites()
    {
        _round = MakeRoundedSprite(64, 20);
        _circle = MakeCircleSprite(64);
    }

    private static Sprite MakeRoundedSprite(int size, float radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Rounded" };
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

    private static Sprite MakeCircleSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Circle" };
        var px = new Color32[size * size];
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                byte a = (byte)(Mathf.Clamp01(half - d) * 255f);
                px[y * size + x] = new Color32(255, 255, 255, a);
            }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    // ------------------------------------------------------------------ canvas

    private void BuildCanvas()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(transform, false);
        }

        var canvasGo = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(RefW, RefH);
        scaler.screenMatchMode = (float)Screen.width / Mathf.Max(1f, Screen.height) < 1f
            ? CanvasScaler.ScreenMatchMode.Expand
            : CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        if (scaler.screenMatchMode == CanvasScaler.ScreenMatchMode.MatchWidthOrHeight)
            scaler.matchWidthOrHeight = 1f;
        _canvasRoot = canvasGo.GetComponent<RectTransform>();

        _bgRoot = Stretch("Background", _canvasRoot);

        var contentGo = new GameObject("Content", typeof(RectTransform));
        _content = contentGo.GetComponent<RectTransform>();
        _content.SetParent(canvasGo.transform, false);
        _content.anchorMin = _content.anchorMax = new Vector2(0.5f, 0.5f);
        _content.sizeDelta = new Vector2(RefW, RefH);
        _content.anchoredPosition = Vector2.zero;

        // safe-area fitting omitted in standalone build
    }

    private RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size, float rot = 0f)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var r = go.GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
        r.sizeDelta = size;
        r.anchoredPosition = pos;
        r.localRotation = Quaternion.Euler(0f, 0f, rot);
        return r;
    }

    private static RectTransform Stretch(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var r = go.GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        return r;
    }

    private Image MakeImage(string name, Transform parent, Vector2 pos, Vector2 size, Color color, Sprite sprite = null, float rot = 0f)
    {
        var r = Rect(name, parent, pos, size, rot);
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = sprite ?? _round;
        img.type = sprite == null || sprite == _round ? Image.Type.Sliced : Image.Type.Simple;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private TextMeshProUGUI Text(string name, Transform parent, Vector2 pos, Vector2 size, string value,
        int fontSize, Color color, TextAlignmentOptions align = TextAlignmentOptions.Center, float rot = 0f)
    {
        var r = Rect(name, parent, pos, size, rot);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = value;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.fontStyle = FontStyles.Bold;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        return t;
    }

    private TextMeshProUGUI OutlinedText(string name, Transform parent, Vector2 pos, Vector2 size, string value,
        int fontSize, Color color)
    {
        var t = Text(name, parent, pos, size, value, fontSize, color);
        var outline = t.gameObject.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = new Vector2(3f, -3f);
        return t;
    }

    private Button MakeButton(string name, Transform parent, Vector2 pos, Vector2 size, string label,
        Color fill, Color textColor, Action onClick, float rot = 0f, int fontSize = 44)
    {
        MakeImage(name + "Shadow", parent, pos + new Vector2(5f, -8f), size, Shadow, _round, rot);
        var img = MakeImage(name, parent, pos, size, fill, _round, rot);
        img.raycastTarget = true;

        var outline = img.gameObject.AddComponent<Outline>();
        outline.effectColor = Outline;
        outline.effectDistance = new Vector2(4f, -5f);
        outline.useGraphicAlpha = true;

        var button = img.gameObject.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
        colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        colors.selectedColor = Color.white;
        colors.colorMultiplier = 1f;
        button.colors = colors;
        if (onClick != null)
            button.onClick.AddListener(() => onClick());

        Text(name + "Label", img.transform, Vector2.zero, size - new Vector2(16f, 8f), label, fontSize, textColor);
        return button;
    }

    // ------------------------------------------------------------------ background

    private void BuildBackground()
    {
        const int w = 360, h = 640;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false) { name = "PaintBackdrop", wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[w * h];

        var top = new Color32(214, 74, 84, 255);
        var bottom = new Color32(43, 27, 61, 255);
        for (int y = 0; y < h; y++)
        {
            float t = y / (float)(h - 1);
            Color c = Color.Lerp(bottom, top, Mathf.Pow(t, 0.9f));
            for (int x = 0; x < w; x++)
            {
                float dx = x / (float)w - 0.46f;
                float dy = y / (float)h - 0.52f;
                float glow = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) * 2.3f);
                c = Color.Lerp(c, new Color(1f, 0.82f, 0.4f), glow * 0.38f);
                px[y * w + x] = c;
            }
        }

        // Loose paint splashes - soft circles, drips and brush strokes.
        var faint = new Color32(255, 209, 102, 34);
        var tealFaint = new Color32(78, 205, 196, 30);
        DrawRing(px, w, h, 58, 552, 70, 7, faint);
        DrawRing(px, w, h, 322, 500, 46, 6, tealFaint);
        DrawRing(px, w, h, 28, 250, 54, 6, tealFaint);
        DrawRing(px, w, h, 332, 170, 78, 8, faint);
        DrawBlob(px, w, h, 90, 470, 26, faint);
        DrawBlob(px, w, h, 300, 320, 18, tealFaint);
        DrawBlob(px, w, h, 64, 90, 30, faint);
        DrawStroke(px, w, h, 226, 596, 76, 8, -24f, tealFaint);
        DrawStroke(px, w, h, 140, 206, 66, 7, 18f, faint);

        tex.SetPixels32(px);
        tex.Apply();
        var raw = Stretch("Backdrop", _bgRoot).gameObject.AddComponent<RawImage>();
        raw.texture = tex;
        raw.raycastTarget = false;

        var fade = Stretch("BottomFade", _bgRoot);
        fade.anchorMax = new Vector2(1f, 0.2f);
        var fadeImg = fade.gameObject.AddComponent<Image>();
        fadeImg.color = new Color(0.09f, 0.04f, 0.14f, 0.5f);
        fadeImg.raycastTarget = false;
    }

    private static void Plot(Color32[] px, int w, int h, int x, int y, Color32 c)
    {
        if (x < 0 || y < 0 || x >= w || y >= h) return;
        int i = y * w + x;
        float a = c.a / 255f;
        px[i] = new Color32(
            (byte)(px[i].r * (1f - a) + c.r * a),
            (byte)(px[i].g * (1f - a) + c.g * a),
            (byte)(px[i].b * (1f - a) + c.b * a),
            255);
    }

    private static void DrawRing(Color32[] px, int w, int h, int cx, int cy, int radius, int thick, Color32 c)
    {
        for (int y = cy - radius - thick; y <= cy + radius + thick; y++)
            for (int x = cx - radius - thick; x <= cx + radius + thick; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                if (Mathf.Abs(d - radius) <= thick) Plot(px, w, h, x, y, c);
            }
    }

    private static void DrawBlob(Color32[] px, int w, int h, int cx, int cy, int r, Color32 c)
    {
        for (int y = cy - r - 8; y <= cy + r + 16; y++)
            for (int x = cx - r - 4; x <= cx + r + 4; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                bool drip = x >= cx - 3 && x <= cx + 3 && y > cy + r && y < cy + r + 16;
                if (d <= r || drip) Plot(px, w, h, x, y, c);
            }
    }

    private static void DrawStroke(Color32[] px, int w, int h, int cx, int cy, int len, int thick, float angle, Color32 c)
    {
        float a = angle * Mathf.Deg2Rad;
        var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        var nrm = new Vector2(-dir.y, dir.x);
        for (int i = -len; i <= len; i++)
            for (int j = -thick; j <= thick; j++)
            {
                var p = new Vector2(cx, cy) + dir * i + nrm * j;
                Plot(px, w, h, (int)p.x, (int)p.y, c);
            }
    }

    // ------------------------------------------------------------------ mascot

    private void BuildMascot()
    {
        var root = Rect("Mascot", _content, new Vector2(-170f, 300f), new Vector2(250f, 310f));

        // Roller head with end caps, then the handle below it.
        MakeImage("RollerHead", root, new Vector2(0f, 58f), new Vector2(186f, 112f), Cream, _round, -4f);
        MakeImage("CapL", root, new Vector2(-96f, 58f), new Vector2(36f, 122f), Coral, _circle, -4f);
        MakeImage("CapR", root, new Vector2(96f, 58f), new Vector2(36f, 122f), Coral, _circle, -4f);
        MakeImage("RollerStripe", root, new Vector2(0f, 34f), new Vector2(168f, 34f), Amber, _round, -4f);

        MakeImage("Handle", root, new Vector2(0f, -66f), new Vector2(30f, 128f), Plum, _round, 6f);
        MakeImage("Grip", root, new Vector2(12f, -122f), new Vector2(44f, 62f), CoralDark, _round, 6f);
        MakeImage("Ferrule", root, new Vector2(0f, -18f), new Vector2(56f, 26f), Amber, _round);

        // Face on the roller head.
        MakeImage("EyeL", root, new Vector2(-36f, 88f), new Vector2(40f, 44f), Color.white, _circle);
        MakeImage("EyeR", root, new Vector2(36f, 88f), new Vector2(40f, 44f), Color.white, _circle);
        MakeImage("PupilL", root, new Vector2(-30f, 86f), new Vector2(16f, 20f), Ink, _circle);
        MakeImage("PupilR", root, new Vector2(42f, 86f), new Vector2(16f, 20f), Ink, _circle);
        MakeImage("Smile", root, new Vector2(0f, 62f), new Vector2(58f, 10f), Coral, _round);

        // Fresh paint drip under the roller.
        MakeImage("Drip", root, new Vector2(-58f, 0f), new Vector2(18f, 46f), Amber, _round);
        MakeImage("Splat", root, new Vector2(-66f, -32f), new Vector2(44f, 20f), Amber, _circle);

        OutlinedText("MascotTag", _content, new Vector2(-170f, 136f), new Vector2(250f, 40f),
            "ROLL INTO COLOUR!", 22, Cream);
    }

    // ------------------------------------------------------------------ main buttons

    private void BuildMainButtons()
    {
        OutlinedText("Title", _content, new Vector2(0f, 566f), new Vector2(680f, 84f),
            "PAINT ROLLER 3D", 64, Cream);
        OutlinedText("Subtitle", _content, new Vector2(0f, 512f), new Vector2(660f, 44f),
            "30 MAZE LEVELS  •  COLOUR EVERY TILE", 22, Ink);

        MakeButton("PlayButton", _content, new Vector2(-112f, 62f), new Vector2(340f, 84f),
            "PLAY", Coral, Cream, Play, 0f, 46);
        MakeButton("HelpButton", _content, new Vector2(-112f, -46f), new Vector2(340f, 84f),
            "HOW TO PLAY", Amber, Ink, OpenHelp, 0f, 38);
        MakeButton("QuitButton", _content, new Vector2(-112f, -154f), new Vector2(340f, 84f),
            "QUIT", Teal, Ink, Quit, 0f, 46);
    }

    // ------------------------------------------------------------------ polaroids

    private void BuildPolaroids()
    {
        CreatePolaroid(new Vector2(196f, 356f), 12f, "ROLL", Coral, CoralDark, false, 0.82f);
        CreatePolaroid(new Vector2(206f, 92f), -7f, "SPLAT", Teal, new Color32(28, 132, 130, 255), true, 1f);
        CreatePolaroid(new Vector2(182f, -204f), 9f, "30 LEVELS", Amber, CoralDark, false, 0.86f);

        MakeImage("ArrowTop", _content, new Vector2(78f, 470f), new Vector2(26f, 26f), Cream, _round, 45f);
        MakeImage("ArrowBottom", _content, new Vector2(96f, -310f), new Vector2(26f, 26f), Cream, _round, 45f);
    }

    private void CreatePolaroid(Vector2 pos, float rot, string caption, Color photoTop, Color photoBottom,
        bool pin, float scale)
    {
        var root = Rect("Polaroid_" + caption, _content, pos, new Vector2(210f * scale, 268f * scale), rot);
        root.localScale = Vector3.one * scale;

        MakeImage("Card", root, Vector2.zero, new Vector2(210f, 268f), Cream, _round);
        var photo = MakeImage("Photo", root, new Vector2(0f, 32f), new Vector2(178f, 172f), photoTop, _round);
        photo.type = Image.Type.Sliced;
        MakeImage("PhotoShade", root, new Vector2(0f, -8f), new Vector2(178f, 84f), photoBottom, _round);

        // Painted swatches instead of game-number blocks.
        MakeImage("Swatch1", root, new Vector2(-48f, 46f), new Vector2(48f, 62f), Amber, _round, -8f);
        MakeImage("Swatch2", root, new Vector2(0f, 58f), new Vector2(52f, 68f), Cream, _round, 4f);
        MakeImage("Swatch3", root, new Vector2(50f, 44f), new Vector2(46f, 58f), Coral, _round, 10f);
        MakeImage("Hole", root, new Vector2(0f, -30f), new Vector2(86f, 34f), new Color32(38, 20, 52, 210), _round);

        Text("Caption", root, new Vector2(0f, -104f), new Vector2(196f, 44f), caption, 26, Plum);
        if (pin)
            MakeImage("Pin", root, new Vector2(104f, 134f), new Vector2(34f, 34f), Amber, _circle);
    }

    private void BuildFooter()
    {
        Text("Footer", _content, new Vector2(0f, -566f), new Vector2(640f, 54f),
            "PAINT ROLLER 3D  •  TOYBOX ARCADE", 26, Amber);
        Text("FooterSub", _content, new Vector2(0f, -602f), new Vector2(640f, 36f),
            "ROLL  •  PAINT  •  REPEAT", 19, Cream);
    }

    // ------------------------------------------------------------------ how to play

    private void BuildHelpPanel()
    {
        var r = Rect("HelpPanel", _content, Vector2.zero, new Vector2(RefW, RefH));
        var dim = r.gameObject.AddComponent<Image>();
        dim.sprite = _round;
        dim.type = Image.Type.Sliced;
        dim.color = new Color(0.11f, 0.05f, 0.18f, 0.96f);
        dim.raycastTarget = true;

        // Card
        var card = MakeImage("HelpCard", r, new Vector2(0f, -20f), new Vector2(640f, 980f), Plum, _round);
        card.raycastTarget = true;
        var outline = card.gameObject.AddComponent<Outline>();
        outline.effectColor = Amber;
        outline.effectDistance = new Vector2(5f, -6f);

        Text("HelpTitle", r, new Vector2(0f, 444f), new Vector2(620f, 80f), "HOW TO PLAY", 60, Amber);
        Text("HelpSub", r, new Vector2(0f, 388f), new Vector2(620f, 44f), "PAINT ROLLER 3D", 24, Cream);

        Text("HelpLine1", r, new Vector2(0f, 262f), new Vector2(600f, 56f),
            "SWIPE TO ROLL THE BALL", 30, Cream);
        Text("HelpLine2", r, new Vector2(0f, 186f), new Vector2(600f, 56f),
            "PAINT EVERY TILE ON THE MAZE", 28, Cream);
        Text("HelpLine3", r, new Vector2(0f, 110f), new Vector2(600f, 56f),
            "DON'T ROLL OFF THE EDGE", 28, Coral);
        Text("HelpLine4", r, new Vector2(0f, 34f), new Vector2(600f, 56f),
            "CLEAR THE MAZE TO ADVANCE", 28, Teal);

        MakeButton("HelpClose", r, new Vector2(0f, -118f), new Vector2(300f, 84f),
            "GOT IT", Coral, Cream, CloseHelp, 0f, 40);

        _helpPanel = r.gameObject;
        _helpPanel.SetActive(false);
    }

    // ------------------------------------------------------------------ navigation

    private static void Click()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClip(Dictionary.nameAudioClipClick);
    }

    private void Play()
    {
        Click();
        if (InSceneGameplay())
        {
            StartGame();
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("PaintRoller");
    }

    private bool InSceneGameplay()
    {
        return GameObject.Find("[GAME MANAGER]") != null && transform.Find("MenuCanvas") != null;
    }

    private void StartGame()
    {
        var canvas = transform.Find("MenuCanvas");
        if (canvas != null) canvas.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }

    /// <summary>Reveals the menu again when in-game exit buttons are used.</summary>
    public void ShowMenu()
    {
        var canvas = transform.Find("MenuCanvas");
        if (canvas != null) canvas.gameObject.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OpenHelp()
    {
        Click();
        _helpPanel.SetActive(true);
    }

    private void CloseHelp()
    {
        Click();
        _helpPanel.SetActive(false);
    }

    private void Quit()
    {
        Click();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
