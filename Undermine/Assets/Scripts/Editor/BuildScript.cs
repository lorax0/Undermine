using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Undermine.EditorTools
{
    public static class BuildScript
    {
        public static void BuildWebGL() => Build(BuildTarget.WebGL, "Builds/WebGL");

        public static void BuildLinux() => Build(BuildTarget.StandaloneLinux64, "Builds/Linux/Undermine.x86_64");

        private static void Build(BuildTarget target, string defaultPath)
        {
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = ArgValue("-buildPath") ?? defaultPath,
                target = target,
                options = HasArg("-development") ? BuildOptions.Development : BuildOptions.None,
                extraScriptingDefines = HasArg("-captureTool") ? new[] { "UNDERMINE_CAPTURE" } : null
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception($"Build failed: {report.summary.result}");
        }

        private static bool HasArg(string name) => Environment.GetCommandLineArgs().Contains(name);

        private static string ArgValue(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
    }
}
