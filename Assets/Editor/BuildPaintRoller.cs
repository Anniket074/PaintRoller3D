using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PaintRollerBuild
{
    [MenuItem("PaintRoller/Build Windows")]
    public static void BuildWindows()
    {
        var opts = new BuildPlayerOptions();
        opts.scenes = new[] { "Assets/PaintRoller/Games/PaintRoller/Scene/PaintRoller.unity" };
        opts.locationPathName = "Builds/Windows/PaintRoller3D/PaintRoller3D.exe";
        opts.target = BuildTarget.StandaloneWindows64;
        opts.options = BuildOptions.None;
        var report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("[PaintRoller] Build result: " + report.summary.result);
    }
}
