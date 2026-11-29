using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Replaces Paint Roller's plain grey fade with an animated "Sunset Paint" level
/// card. Shows LEVEL N + a themed level name when a level begins, and a
/// "LEVEL CLEARED / NEXT LEVEL" card when the player completes one.
/// Installed automatically in every Paint Roller scene; no scene wiring needed.
/// </summary>
public class PaintRollerLevelCard : MonoBehaviour
{
    private static readonly string[] LevelNames =
    {
        "FIRST STROKE", "WARM UP", "TWIST & TURN", "COLOUR RUSH",
        "THE LONG WAY", "PAINT PATH", "CORNER HOUSE", "SPLAT ZONE",
        "MINDFUL MAZE", "DOUBLE LOOP", "ROLL WITH IT", "FINAL COAT"
    };

    private static readonly Color Plum = new Color32(43, 27, 61, 255);
    private static readonly Color Cream = new Color32(255, 247, 237, 255);
    private static readonly Color Coral = new Color32(255, 107, 107, 255);
    private static readonly Color Amber = new Color32(255, 209, 102, 255);
    private static readonly Color Teal = new Color32(78, 205, 196, 255);

    private CanvasGroup _group;
    private GameObject _dim;
    private RectTransform _card;
    private Image _cardImage;
    private Outline _cardOutline;
    private TMP_Text _kicker;
    private TMP_Text _number;
    private TMP_Text _name;
    private TMP_Text _hint;
    private GameObject _legacyWinText;

    private bool _shownIntro;
    private bool _winShown;
    private bool _busy;
    private Sprite _round;

    internal static void Install()
    {
        if (FindObjectOfType<GM_Roller_Splat>() == null) return;
        if (FindObjectOfType<PaintRollerLevelCard>() != null) return;

        var go = new GameObject("PaintRollerLevelCard");
        go.AddComponent<PaintRollerLevelCard>();
    }

    private void Awake()
    {
        _round = MakeRoundedSprite(64, 18);
        Build();
    }

    private void Update()
    {
        if (GM_Roller_Splat.Instance == null) return;

        // GM_Roller_Splat.ShowLevelCompletedUI() activates this text on EVERY
        // completed level (including the last one), so it is the reliable
        // trigger for the celebration card. The old level-increment check could
        // be missed when a card was still animating.
        bool winActive = _legacyWinText != null && _legacyWinText.activeSelf;
        if (winActive && !_winShown)
        {
            // Latch both flags: when the win card finishes its animation the
            // intro must NOT play in the same level - the next level's scene
            // reload creates a fresh card that shows its own intro.
            _winShown = true;
            _shownIntro = true;
            StopAllCoroutines();
            _busy = false;
            PlayCleared(CurrentLevel() + 1);
        }

        int level = CurrentLevel();

        if (_shownIntro || _busy || LevelHiddenByMenu()) return;

        var canvas = GameObject.Find("MenuCanvas");
        if (canvas != null && canvas.activeSelf) return;
        if (Time.timeScale <= 0f) return;

        _shownIntro = true;
        PlayIntro(level + 1);
    }

    private void LateUpdate()
    {
        // The themed card replaces the plain legacy banner; keep it hidden so
        // the celebration reads clearly on every level.
        if (_legacyWinText != null && _legacyWinText.activeSelf)
            _legacyWinText.SetActive(false);
    }

    private static bool LevelHiddenByMenu()
    {
        var menu = FindObjectOfType<PaintRollerMainMenu>();
        return menu != null && menu.transform.Find("MenuCanvas") != null &&
               menu.transform.Find("MenuCanvas").gameObject.activeSelf;
    }

    private int CurrentLevel()
    {
        var gm = GM_Roller_Splat.Instance;
        var field = gm.GetType().GetField("_currentLevel",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Public);
        return field != null ? (int)field.GetValue(gm) : 0;
    }

    // ------------------------------------------------------------------ UI build

    private void Build()
    {
        var canvasGo = new GameObject("LevelCardCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(720f, 1280f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        _group = canvasGo.AddComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.blocksRaycasts = false;
        _group.interactable = false;

        // Soft dim so the freshly generated maze shows through.
        _dim = Stretch("Dim", canvasGo.transform).gameObject;
        var dimImg = _dim.AddComponent<Image>();
        dimImg.color = new Color32(43, 27, 61, 165);
        dimImg.raycastTarget = false;

        var card = Rect("Card", canvasGo.transform, Vector2.zero, new Vector2(560f, 540f));
        _card = card;
        var cardImg = card.gameObject.AddComponent<Image>();
        cardImg.sprite = _round;
        cardImg.type = Image.Type.Sliced;
        cardImg.color = Plum;
        cardImg.raycastTarget = false;
        _cardImage = cardImg;
        var outline = card.gameObject.AddComponent<Outline>();
        outline.effectColor = Coral;
        outline.effectDistance = new Vector2(5f, -6f);
        _cardOutline = outline;

        _legacyWinText = GameObject.Find("[INTERFACE]/[UI_CANVAS]/UI_Menu/Body/Win_Level_Text");
        var shadow = card.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color32(20, 8, 32, 220);
        shadow.effectDistance = new Vector2(8f, -12f);

        _kicker = Tmp("Kicker", card, new Vector2(0f, 150f), new Vector2(480f, 56f), "LEVEL", 36, Amber);
        _number = Tmp("Number", card, new Vector2(0f, 36f), new Vector2(480f, 190f), "1", 172, Cream);
        _name = Tmp("Name", card, new Vector2(0f, -84f), new Vector2(500f, 60f), "FIRST STROKE", 32, Coral);
        _hint = Tmp("Hint", card, new Vector2(0f, -132f), new Vector2(500f, 44f), "PAINT EVERY TILE", 22, Teal);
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

    private static RectTransform Rect(string name, Transform parent, Vector2 pos, Vector2 size, float rot = 0f)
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

    private static TMP_Text Tmp(string name, Transform parent, Vector2 pos, Vector2 size, string value, int fontSize, Color color)
    {
        var r = Rect(name, parent, pos, size);
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = value;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = FontStyles.Bold;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        return t;
    }

    // ------------------------------------------------------------------ animation

    private void PlayIntro(int level)
    {
        StartCoroutine(Present("LEVEL", level.ToString(),
            LevelNames[(level - 1) % LevelNames.Length], "PAINT EVERY TILE TO CLEAR THE MAZE",
            false, 1.15f));
    }

    private void PlayCleared(int completedLevel)
    {
        StartCoroutine(Present("LEVEL CLEARED!", completedLevel.ToString(),
            "NEXT: " + LevelNames[completedLevel % LevelNames.Length], "GET READY FOR THE NEXT MAZE",
            true, 0.9f));
    }

    private System.Collections.IEnumerator Present(string kicker, string number, string name, string hint,
        bool celebrate, float hold)
    {
        _busy = true;

        // Level intro is a compact strip near the top with no dim overlay;
        // the win card is a full centred celebration card. They must never
        // be mistaken for each other.
        _dim.SetActive(celebrate);
        _cardImage.color = celebrate ? new Color32(72, 42, 92, 255) : Plum;
        _cardOutline.effectColor = celebrate ? Amber : Coral;

        _card.sizeDelta = celebrate ? new Vector2(560f, 540f) : new Vector2(470f, 250f);
        _card.anchoredPosition = celebrate ? Vector2.zero : new Vector2(0f, 390f);

        _kicker.text = kicker;
        _kicker.fontSize = celebrate ? 44f : 32f;
        _kicker.rectTransform.anchoredPosition = celebrate ? new Vector2(0f, 150f) : new Vector2(0f, 74f);
        _number.text = number;
        _number.fontSize = celebrate ? 172 : 104;
        _number.rectTransform.sizeDelta = celebrate ? new Vector2(480f, 190f) : new Vector2(420f, 120f);
        _number.rectTransform.anchoredPosition = celebrate ? new Vector2(0f, 36f) : new Vector2(0f, -4f);
        _name.text = name;
        _hint.text = hint;
        _hint.gameObject.SetActive(celebrate);

        _card.localScale = Vector3.one * 0.82f;

        yield return FadeScale(0f, 1f, 0.82f, 1f, 0.35f);
        yield return new WaitForSecondsRealtime(hold);
        yield return FadeScale(1f, 0f, 1f, 1.08f, 0.3f);

        _busy = false;
    }

    private System.Collections.IEnumerator FadeScale(float fromAlpha, float toAlpha, float fromScale, float toScale, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duration);
            float eased = k * k * (3f - 2f * k);
            _group.alpha = Mathf.Lerp(fromAlpha, toAlpha, eased);
            _card.localScale = Vector3.one * Mathf.Lerp(fromScale, toScale, eased);
            yield return null;
        }
    }

    // ------------------------------------------------------------------ sprites

    private static Sprite MakeRoundedSprite(int size, float radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "CardRounded" };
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
}
