using UnityEngine;

/// <summary>
/// The Paint Roller scene ships with near-full ambient and reflection light,
/// which washes out the maze. Applies a softer, more contrasty lighting setup
/// after every level load so tiles read clearly without looking blown out.
/// </summary>
public static class PaintRollerLighting
{
    private const float DirectionalIntensity = 0.72f;
    private const float AmbientIntensity = 0.62f;
    private const float ReflectionIntensity = 0.55f;

    internal static void Apply()
    {
        foreach (var light in Object.FindObjectsOfType<Light>())
        {
            if (light == null || light.type != LightType.Directional) continue;
            light.intensity = DirectionalIntensity;
        }

        RenderSettings.ambientIntensity = AmbientIntensity;
        RenderSettings.reflectionIntensity = ReflectionIntensity;

        // Slightly deeper ambient/fog tones restore contrast to the white maze.
        RenderSettings.ambientSkyColor = new Color32(214, 204, 226, 255);
        RenderSettings.ambientEquatorColor = new Color32(178, 196, 214, 255);
        RenderSettings.ambientGroundColor = new Color32(146, 136, 164, 255);
        RenderSettings.fogColor = new Color32(226, 202, 220, 255);
        RenderSettings.fogDensity = 0.010f;
    }
}
