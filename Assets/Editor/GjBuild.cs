using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

// Build helpers for the recovered Subway Surf project.
// Android: Unity -batchmode -quit -projectPath <project> -executeMethod GjBuild.Android
// Optional output: -gjoutput=/absolute/path/game.apk
// WebGL entry point is retained for reproducing the original web build.
public static class GjBuild
{
    static void IncludeProjectShaders()
    {
        var graphics = new SerializedObject(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("ProjectSettings/GraphicsSettings.asset"));
        var list = graphics.FindProperty("m_AlwaysIncludedShaders");
        if (list == null) return;
        var have = Enumerable.Range(0, list.arraySize).Select(i => list.GetArrayElementAtIndex(i).objectReferenceValue).ToList();
        foreach (string guid in AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Shader", "Assets/Resources/shaders" }))
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guid));
            if (shader == null || have.Contains(shader)) continue;
            list.InsertArrayElementAtIndex(list.arraySize);
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            have.Add(shader);
        }
        graphics.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    static string GetOutput(string fallback)
    {
        string arg = Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("-gjoutput="));
        return arg == null ? Path.GetFullPath(fallback) : Path.GetFullPath(arg.Substring("-gjoutput=".Length));
    }

    static string[] GetScenes()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) throw new Exception("No enabled scenes in EditorBuildSettings.");
        return scenes;
    }

    public static void Android()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
            !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new Exception("Could not switch Unity build target to Android.");

        // This recovered game contains GLSL-based project shaders; GLES3 is the safest initial Android API.
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.androidIsGame = true;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;
        PlayerSettings.runInBackground = false;
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Minimal);
        PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.Android, Il2CppCompilerConfiguration.Release);
        PlayerSettings.SetIl2CppCodeGeneration(UnityEditor.Build.NamedBuildTarget.Android, UnityEditor.Build.Il2CppCodeGeneration.OptimizeSpeed);
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.mrlana.subwaysurfandroid");
        PlayerSettings.productName = "Subway Surf";

        IncludeProjectShaders();
        string output = GetOutput("Builds/Android/SubwaySurf.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = GetScenes(), locationPathName = output, target = BuildTarget.Android,
            options = Environment.GetCommandLineArgs().Contains("-gjdev") ? BuildOptions.Development : BuildOptions.None
        });
        Debug.Log("GJ ANDROID BUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors + " output=" + output);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Android build failed. Check the Unity Editor log.");
    }

    // Original WebGL build entry point. Kept separate from Android configuration.
    public static void WebGL()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL &&
            !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new Exception("Could not switch Unity build target to WebGL.");
        IncludeProjectShaders();
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = GetScenes(), locationPathName = GetOutput("Builds/WebGL"), target = BuildTarget.WebGL,
            options = Environment.GetCommandLineArgs().Contains("-gjdev") ? BuildOptions.Development : BuildOptions.None
        });
        Debug.Log("GJ WEBGL BUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors);
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("WebGL build failed. Check the Unity Editor log.");
    }
}
