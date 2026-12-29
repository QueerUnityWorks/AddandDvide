using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class NumberWebBuild
{
    public static void Run()
    {
        var previous = PlayerSettings.WebGL.compressionFormat;
        try
        {
            // Pages does not supply Unity's gzip/Brotli response headers.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
                .Select(scene => scene.path).ToArray();
            var report = BuildPipeline.BuildPlayer(scenes, "Logs/Publish/WebGL",
                BuildTarget.WebGL, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception(report.summary.result.ToString());
        }
        finally
        {
            PlayerSettings.WebGL.compressionFormat = previous;
            AssetDatabase.SaveAssets();
        }
    }
}
