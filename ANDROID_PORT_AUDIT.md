# Subway Surf — Android port audit (Unity 2022.3.62f3)

## What was changed in this package
- ZIP paths were normalized from Windows backslashes to standard Unity folder paths. This is important: the original archive stores backslashes inside ZIP entry names, which can unpack incorrectly on Linux/macOS/automation runners.
- Added a portable Android build entry point to `Assets/Editor/GjBuild.cs` (`GjBuild.Android`). It switches to Android, selects IL2CPP, ARM64, API 23 minimum, portrait, GLES3, minimal managed stripping, and builds an APK. The original WebGL build entry point remains available.
- Removed the old machine-specific trigger polling and hard-coded `E:/UnityDL` / `C:/Users/Mauro/...` paths from the build helper.
- Kept WebGL-only `.jslib` and web template assets in their original folders. Unity excludes `Assets/Plugins/WebGL` for Android; deleting these would damage the recoverable WebGL source.
- Kept both enabled scenes (`LoadScene` and `Merge`) and all recovered assets/scripts.

## Evidence from the recovered project
- Unity version: `2022.3.62f3`.
- 2,018 C# files, 948 prefabs, 595 `.asset` files, 2 scenes.
- Existing Android-oriented code exists, including Android purchase provider and Adverty Android platform wrappers.
- `TrainingOptions.cs` has WebGL-only imports for browser mode/graphics; non-WebGL fallback implementations already use `PlayerPrefs`, so these calls do not require Android JavaScript stubs.
- `GjNativeStubs.jslib` is WebGL-only and supplies browser/site behavior. It is intentionally retained and should not be copied into Android.
- `GameCenterPlugin.cs` contains iOS/Game Center `__Internal` calls marked conditional for iOS; Android should not invoke Game Center.
- Existing custom build script forced WebGL and contained absolute paths from another machine; this was replaced with portable explicit build methods.

## Known porting work still requiring Unity Editor/device validation
This is a source recovery, not a completed APK. A real Android build may expose additional issues because the project is decompiled/recovered and no Unity Editor build was run in this environment.

1. **Native SDKs and plugins:** The archive contains no `.aar`, `.jar`, or `.so` files. The C# wrappers for Adverty, analytics, notifications, and monetization must be checked against the exact SDK versions expected by the recovered scripts. Do not add arbitrary SDK binaries: they must match the plugin API and game integration.
2. **Web-only behavior:** `GjIsOriginalMode`, `GjGetGraphics`, and `GjSetGraphics` use browser query/localStorage only in WebGL. Android uses PlayerPrefs fallback. Site-only unlock/save JavaScript is not part of Android and any intended gameplay effect must be reimplemented in C# or a native Android bridge if needed.
3. **Graphics/shaders:** The recovered build helper indicates project shaders were rewritten as GLSL (`GLSLPROGRAM`) and explicitly used OpenGLES3 on WebGL. Android is initially pinned to GLES3 for compatibility. Shader compilation and visual parity must be checked on device; unsupported shader constructs may need Android-specific shader variants.
4. **AssetBundles/content:** Verify all referenced AssetBundles are present or downloadable and that their manifests/URLs are reachable from Android. Confirm casing and StreamingAssets/resource paths on a case-sensitive Android filesystem.
5. **Runtime services:** Cloud save, login, ads, in-app purchases, analytics, and push notifications need live credentials/configuration and supported Android SDKs. Their presence as C# source does not prove the backend or native service is configured.
6. **Input/lifecycle:** Validate touch controls, pause/resume, incoming-call handling, audio focus, safe areas, and back-button behavior on Android.
7. **Build validation:** Open with Unity 2022.3.62f3, install Android Build Support + SDK/NDK + OpenJDK through Unity Hub, then run `GjBuild.Android`. Resolve compile/import errors from the Editor log before claiming a successful APK.

## Build command
From a machine with Unity 2022.3.62f3 and Android Build Support installed:

```bash
Unity -batchmode -quit -projectPath "/path/to/project" -executeMethod GjBuild.Android -gjoutput="/path/to/SubwaySurf.apk"
```

Add `-gjdev` for a Development Build. This command requires the Android module in that Unity installation.

## Important limitation
No APK is included and no successful Unity build is claimed. The project is prepared for an Android build attempt; full port completion depends on resolving native SDKs, runtime behavior, shaders, bundles, and the actual Unity build log/device testing.
