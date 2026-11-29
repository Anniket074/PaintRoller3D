using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ToyboxTools
{
    /// <summary>
    /// Temporary capture helper: plays the open scene for a moment, composites every active
    /// camera (3D + HUD) into a portrait screenshot and quits the editor.
    /// </summary>
    public class ToyboxAutoShot : MonoBehaviour
    {
        public string outputPath;
        public int width = 1080;
        public int height = 1920;

        private IEnumerator Start()
        {
            yield return new WaitForSecondsRealtime(3f);

            var cameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
            var active = new List<Camera>();
            foreach (var cam in cameras)
            {
                if (cam.isActiveAndEnabled)
                    active.Add(cam);
            }

            active.Sort((a, b) => a.depth.CompareTo(b.depth));

            if (active.Count == 0)
            {
                Debug.LogError("[Toybox] No active camera.");
                Quit();
                yield break;
            }

            Camera overlayCamera = active[active.Count - 1];

            var savedModes = new List<(Canvas canvas, RenderMode mode, Camera camera, float plane)>();
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    continue;

                savedModes.Add((canvas, canvas.renderMode, canvas.worldCamera, canvas.planeDistance));
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = overlayCamera;
                canvas.planeDistance = 5f;
            }

            Canvas.ForceUpdateCanvases();
            yield return null;
            Canvas.ForceUpdateCanvases();

            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var savedTargets = new RenderTexture[active.Count];
            var savedAspects = new float[active.Count];
            var savedClears = new CameraClearFlags[active.Count];

            for (int i = 0; i < active.Count; i++)
            {
                var cam = active[i];
                savedTargets[i] = cam.targetTexture;
                savedAspects[i] = cam.aspect;
                savedClears[i] = cam.clearFlags;

                cam.aspect = (float)width / height;
                cam.targetTexture = rt;
                cam.clearFlags = i == 0 ? cam.clearFlags : CameraClearFlags.Depth;
                cam.Render();
            }

            RenderTexture.active = rt;
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            RenderTexture.active = null;

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "Screenshots");
            File.WriteAllBytes(outputPath, texture.EncodeToPNG());
            WriteReport(outputPath + ".txt", active);

            for (int i = 0; i < active.Count; i++)
            {
                active[i].targetTexture = savedTargets[i];
                active[i].aspect = savedAspects[i];
                active[i].clearFlags = savedClears[i];
            }

            foreach (var state in savedModes)
            {
                state.canvas.renderMode = state.mode;
                state.canvas.worldCamera = state.camera;
                state.canvas.planeDistance = state.plane;
            }

            Destroy(rt);
            Destroy(texture);

            Debug.Log("[Toybox] Captured " + outputPath + " (" + active.Count + " cameras)");

            yield return new WaitForSecondsRealtime(0.3f);
            Quit();
        }

        private static void WriteReport(string path, List<Camera> cameras)
        {
            var sb = new StringBuilder();

            sb.AppendLine("CAMERAS");
            foreach (var cam in cameras)
                sb.AppendLine($"  {cam.name} depth={cam.depth:0.0} clear={cam.clearFlags} bg={cam.backgroundColor} ortho={cam.orthographic} fov={cam.fieldOfView:0.0}");

            sb.AppendLine($"AMBIENT mode={RenderSettings.ambientMode} sky={RenderSettings.ambientSkyColor} equator={RenderSettings.ambientEquatorColor} ground={RenderSettings.ambientGroundColor} intensity={RenderSettings.ambientIntensity:0.00}");
            sb.AppendLine($"SKYBOX {(RenderSettings.skybox != null ? RenderSettings.skybox.name : "none")} fog={RenderSettings.fog} fogColor={RenderSettings.fogColor}");

            foreach (var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
                sb.AppendLine($"LIGHT {light.name} type={light.type} color={light.color} intensity={light.intensity:0.00} enabled={light.enabled}");

            foreach (var renderer in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                var mat = renderer.sharedMaterial;
                if (mat == null)
                    continue;

                if (renderer.name.ToLowerInvariant().Contains("wall") || renderer.name.ToLowerInvariant().Contains("floor") ||
                    mat.name.ToLowerInvariant().Contains("wall") || mat.name.ToLowerInvariant().Contains("floor"))
                {
                    sb.AppendLine($"RENDERER {renderer.name} material={mat.name} color={(mat.HasProperty("_Color") ? mat.GetColor("_Color").ToString() : "n/a")}");
                }
            }

            File.WriteAllText(path, sb.ToString());
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            EditorApplication.Exit(0);
#else
            Application.Quit();
#endif
        }
    }
}
