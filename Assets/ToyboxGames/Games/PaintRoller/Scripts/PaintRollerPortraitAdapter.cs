using UnityEngine;
using UnityEngine.UI;

public class PaintRollerPortraitAdapter : MonoBehaviour
{
    [SerializeField] private Vector2 _designResolution = new Vector2(720f, 1280f);
    [SerializeField] private float _designVerticalFov = 63f;

    private CanvasScaler _scaler;
    private Camera _mainCamera;
    private RectTransform[] _uiRoots;
    private float _designHorizontalFov;

    private void Awake()
    {
        Screen.orientation = ScreenOrientation.Portrait;

        _designHorizontalFov = 2f * Mathf.Atan(
            Mathf.Tan(_designVerticalFov * Mathf.Deg2Rad * 0.5f) *
            (_designResolution.x / _designResolution.y)) * Mathf.Rad2Deg;

        _scaler = GetComponent<CanvasScaler>();
        if (_scaler != null)
        {
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _scaler.referenceResolution = _designResolution;
            _scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        Canvas canvas = GetComponent<Canvas>();
        if (canvas != null)
        {
            var roots = new System.Collections.Generic.List<RectTransform>();
            foreach (Transform child in canvas.transform)
            {
                RectTransform rt = child.GetComponent<RectTransform>();
                if (rt != null) roots.Add(rt);
            }
            _uiRoots = roots.ToArray();
        }

        _mainCamera = Camera.main;
        Apply();
    }

    private void LateUpdate()
    {
        Apply();
    }

    private void Apply()
    {
        ApplyCamera();
        ApplySafeArea();
    }

    private void ApplyCamera()
    {
        if (_mainCamera == null || _mainCamera.orthographic) return;
        float aspect = _mainCamera.aspect;
        if (aspect <= 0f) return;

        float verticalFov = 2f * Mathf.Atan(
            Mathf.Tan(_designHorizontalFov * Mathf.Deg2Rad * 0.5f) / aspect) * Mathf.Rad2Deg;
        if (!Mathf.Approximately(_mainCamera.fieldOfView, verticalFov))
            _mainCamera.fieldOfView = verticalFov;
    }

    private void ApplySafeArea()
    {
        if (_uiRoots == null) return;
        Rect safe = Screen.safeArea;
        if (safe.width <= 0f || safe.height <= 0f) return;

        float width = Screen.width > 0 ? Screen.width : 1f;
        float height = Screen.height > 0 ? Screen.height : 1f;
        Vector2 min = new Vector2(safe.xMin / width, safe.yMin / height);
        Vector2 max = new Vector2(safe.xMax / width, safe.yMax / height);

        foreach (RectTransform rt in _uiRoots)
        {
            if (rt == null) continue;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}