using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif

namespace HR.Editor
{
    public static class IosExport
    {
        const string Tag = "[HypnoticRings]";
        const string FolderName = "ios";
        const string EnvBuildNumber = "HYPNOTICRINGS_IOS_BUILD";

        public static string OutputDirectory => Path.Combine(ReleaseSettings.OutputDirectory, FolderName);

        [MenuItem("Hypnotic Rings/Release/Export iOS Project")]
        public static void ExportMenu() => Export();

        public static void CIExport()
        {
            bool ok = false;
            try { ok = Export(); }
            catch (Exception e) { Debug.LogError($"{Tag} iOS export FAILED: {e}"); }
            EditorApplication.Exit(ok ? 0 : 1);
        }

        static void ApplySettings()
        {
            ProjectSetup.ApplyPlayerSettings();
            ProjectSetup.ApplyStripping();
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;

            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.allowDebugging = false;
            EditorUserBuildSettings.connectProfiler = false;

            string number = Environment.GetEnvironmentVariable(EnvBuildNumber);
            if (!string.IsNullOrEmpty(number)) PlayerSettings.iOS.buildNumber = number;

            ApplyIcons();
            AssetDatabase.SaveAssets();
        }

        static void ApplyIcons()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ReleaseSettings.IconPath);
            if (icon == null) throw new FileNotFoundException("the app icon is missing", ReleaseSettings.IconPath);

            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.iOS))
            {
                var slots = PlayerSettings.GetPlatformIcons(NamedBuildTarget.iOS, kind);
                foreach (var slot in slots)
                    for (int layer = 0; layer < slot.maxLayerCount; layer++) slot.SetTexture(icon, layer);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.iOS, kind, slots);
            }
        }

        static bool Export()
        {
            ApplySettings();

            var missing = AdIdsWriter.Problems(BuildTarget.iOS);
            bool live = missing.Count == 0;
            Debug.Log(live
                ? $"{Tag} iOS ad ids: live"
                : $"{Tag} iOS ad ids: TEST, not for the store\n  - " + string.Join("\n  - ", missing));

            Directory.CreateDirectory(OutputDirectory);

            BuildReport report;
            try
            {
                if (live) AdIdsWriter.WriteLive(BuildTarget.iOS);
                else AdIdsWriter.WriteTest(BuildTarget.iOS);

                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = ReleaseSettings.ScenePaths,
                    locationPathName = OutputDirectory,
                    target = BuildTarget.iOS,
                    targetGroup = BuildTargetGroup.iOS,
                    options = BuildOptions.None
                });
            }
            finally
            {
                AdIdsWriter.WriteTest(BuildTarget.iOS);
            }

            bool ok = report.summary.result == BuildResult.Succeeded;
            Debug.Log($"{Tag} iOS export {report.summary.result}, {report.summary.totalErrors} error(s): {OutputDirectory}");
            return ok && DeclareEncryption(OutputDirectory);
        }

        static bool DeclareEncryption(string output)
        {
#if UNITY_IOS
            string path = Path.Combine(output, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(path);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.WriteToFile(path);
            return true;
#else
            Debug.LogError($"{Tag} launch Unity with -buildTarget iOS");
            return false;
#endif
        }
    }
}
