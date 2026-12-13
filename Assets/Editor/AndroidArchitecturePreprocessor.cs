using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Apply the Android ABI as soon as the Editor loads the project.
// Unity Cloud Build performs some Android validation before build callbacks,
// so setting this only in OnPreprocessBuild can be too late.
[InitializeOnLoad]
public sealed class AndroidArchitecturePreprocessor : IPreprocessBuildWithReport
{
    static AndroidArchitecturePreprocessor()
    {
        ForceAndroidArchitecture("Editor initialization");
    }

    public int callbackOrder => -10000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android)
            return;

        ForceAndroidArchitecture("pre-build callback");
    }

    private static void ForceAndroidArchitecture(string stage)
    {
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        Debug.Log(
            "[AndroidArchitecturePreprocessor] " + stage +
            ": Android target architectures = " +
            PlayerSettings.Android.targetArchitectures
        );
    }
}
