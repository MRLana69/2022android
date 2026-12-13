using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Enforce a valid Android ABI before Unity Cloud Build validates Player Settings.
// UBA invokes Unity's default Cloud Build entry point, so this callback is
// used instead of relying on the separate GjBuild.Android method.
public sealed class AndroidArchitecturePreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => -10000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android)
            return;

        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        Debug.Log(
            "[AndroidArchitecturePreprocessor] Android target architectures forced to ARM64. " +
            "Current value: " + PlayerSettings.Android.targetArchitectures
        );
    }
}
