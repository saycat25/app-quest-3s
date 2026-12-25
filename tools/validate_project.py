#!/usr/bin/env python3
"""Static structure checks for App Quest 3S.

This validator checks files and configuration only. It does not compile Unity C#
or prove that the app runs on a Quest headset.
"""
from __future__ import annotations

import json
import re
import xml.etree.ElementTree as ET
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "UnityProject"
PLUGIN = PROJECT / "Assets" / "Plugins" / "Android" / "QuestMedia.androidlib"

required_files = [
    PROJECT / "Packages" / "manifest.json",
    PROJECT / "ProjectSettings" / "ProjectVersion.txt",
    PROJECT / "Assets" / "App" / "Scripts" / "QuestApp.Runtime.asmdef",
    PROJECT / "Assets" / "App" / "Scripts" / "AppBootstrap.cs",
    PROJECT / "Assets" / "Tests" / "EditMode" / "QuestApp.EditModeTests.asmdef",
    PROJECT / "Assets" / "Tests" / "EditMode" / "AppSettingsTests.cs",
    PROJECT / "Assets" / "Tests" / "EditMode" / "AppModuleCatalogTests.cs",
    PROJECT / "Assets" / "Tests" / "EditMode" / "WorldButtonTests.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "XR" / "WorldUiRaycaster.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "UI" / "WorldButton.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "UI" / "AmbientRotation.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "Modules" / "AppModuleCatalog.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "Media" / "LocalMediaPlayer.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "Media" / "MediaFilePicker.cs",
    PROJECT / "Assets" / "App" / "Scripts" / "Media" / "MediaImportReceiver.cs",
    PROJECT / "Assets" / "App" / "Editor" / "StarterSceneBuilder.cs",
    PROJECT / "docs" / "UNITY_SETUP.md",
    ROOT / "docs" / "RELEASE_CHECKLIST.md",
    ROOT / "CHANGELOG.md",
    PLUGIN / "build.gradle",
    PLUGIN / "proguard-rules.pro",
    PLUGIN / "src" / "main" / "AndroidManifest.xml",
    PLUGIN / "src" / "main" / "java" / "com" / "appquest3s" / "media" / "MediaPicker.java",
    PLUGIN / "src" / "main" / "java" / "com" / "appquest3s" / "media" / "MediaPickerActivity.java",
]

missing = [str(path.relative_to(ROOT)) for path in required_files if not path.is_file()]
if missing:
    raise SystemExit("Missing required project files:\n- " + "\n- ".join(missing))

def validate_balanced_delimiters(path: Path) -> None:
    source = path.read_text(encoding="utf-8")
    pairs = {")": "(", "]": "[", "}": "{"}
    stack: list[tuple[str, int]] = []
    state = "code"
    escaped = False
    index = 0

    while index < len(source):
        char = source[index]
        next_char = source[index + 1] if index + 1 < len(source) else ""

        if state == "line_comment":
            if char == "\n":
                state = "code"
            index += 1
            continue

        if state == "block_comment":
            if char == "*" and next_char == "/":
                state = "code"
                index += 2
                continue
            index += 1
            continue

        if state in ("string", "char"):
            if escaped:
                escaped = False
            elif char == "\\":
                escaped = True
            elif (state == "string" and char == '"') or (state == "char" and char == "'"):
                state = "code"
            index += 1
            continue

        if char == "/" and next_char == "/":
            state = "line_comment"
            index += 2
            continue
        if char == "/" and next_char == "*":
            state = "block_comment"
            index += 2
            continue
        if char == '"':
            state = "string"
            index += 1
            continue
        if char == "'":
            state = "char"
            index += 1
            continue

        if char in "([{":
            stack.append((char, index))
        elif char in pairs:
            if not stack or stack[-1][0] != pairs[char]:
                raise SystemExit(f"Unbalanced delimiter in {path.relative_to(ROOT)} at offset {index}.")
            stack.pop()

        index += 1

    if state in ("block_comment", "string", "char"):
        raise SystemExit(f"Unclosed {state} in {path.relative_to(ROOT)}.")
    if stack:
        delimiter, offset = stack[-1]
        raise SystemExit(f"Unclosed delimiter {delimiter} in {path.relative_to(ROOT)} at offset {offset}.")


for source_file in list(PROJECT.rglob("*.cs")) + list(PLUGIN.rglob("*.java")):
    validate_balanced_delimiters(source_file)

manifest_path = PROJECT / "Packages" / "manifest.json"
try:
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
except json.JSONDecodeError as exc:
    raise SystemExit(f"Invalid Unity package manifest: {exc}") from exc

dependencies = manifest.get("dependencies", {})
expected_dependencies = {
    "com.unity.inputsystem",
    "com.unity.xr.management",
    "com.unity.xr.openxr",
    "com.unity.modules.unitywebrequest",
    "com.unity.modules.unitywebrequestaudio",
    "com.unity.render-pipelines.universal",
    "com.unity.test-framework",
    "com.meta.xr.sdk.all",
}
missing_dependencies = sorted(expected_dependencies.difference(dependencies))
if missing_dependencies:
    raise SystemExit("Missing Unity dependencies: " + ", ".join(missing_dependencies))

registry_found = any(
    registry.get("url") == "https://npm.developer.oculus.com"
    and "com.meta.xr.sdk" in registry.get("scopes", [])
    for registry in manifest.get("scopedRegistries", [])
)
if not registry_found:
    raise SystemExit("Meta XR scoped registry is missing from the Unity manifest.")

test_asmdef_path = PROJECT / "Assets" / "Tests" / "EditMode" / "QuestApp.EditModeTests.asmdef"
try:
    test_asmdef = json.loads(test_asmdef_path.read_text(encoding="utf-8"))
except json.JSONDecodeError as exc:
    raise SystemExit(f"Invalid EditMode test assembly definition: {exc}") from exc
if "TestAssemblies" not in test_asmdef.get("optionalUnityReferences", []):
    raise SystemExit("EditMode test assembly is missing the TestAssemblies reference.")

settings_tests = (PROJECT / "Assets" / "Tests" / "EditMode" / "AppSettingsTests.cs").read_text(encoding="utf-8")
catalog_tests = (PROJECT / "Assets" / "Tests" / "EditMode" / "AppModuleCatalogTests.cs").read_text(encoding="utf-8")
button_tests = (PROJECT / "Assets" / "Tests" / "EditMode" / "WorldButtonTests.cs").read_text(encoding="utf-8")
for marker in (
    "Normalize_ClampsThemeAndScale_AndUpgradesSchema",
    "Normalize_ClampsUiScaleToMinimum",
    "Normalize_RepairsNonFiniteUiScale",
    "SaveAndLoad_PreservesUserPreferences",
    "Load_LegacySchema_EnablesHapticsByDefault",
    "Load_MissingFile_ReturnsSafeDefaults",
    "Save_NullSettings_ReturnsFalse",
):
    if marker not in settings_tests:
        raise SystemExit(f"Expected settings test is missing: {marker}")

for marker in ("All_ContainsExpectedUniqueModuleDefinitions", "Find_ReturnsModuleById", "Find_UnknownId_ReturnsNull"):
    if marker not in catalog_tests:
        raise SystemExit(f"Expected module catalog test is missing: {marker}")

test_case_count = sum(
    len(re.findall(r"\[(?:Test|TestCase)\b", test_file.read_text(encoding="utf-8")))
    for test_file in (PROJECT / "Assets" / "Tests" / "EditMode").glob("*Tests.cs")
)
if test_case_count != 15:
    raise SystemExit(f"Expected 15 EditMode test cases, found {test_case_count}.")

for marker in ("Press_InvokesRegisteredAction", "Hover_RemainsActiveUntilAllPointersLeave"):
    if marker not in button_tests:
        raise SystemExit(f"Expected world button test is missing: {marker}")

version_text = (PROJECT / "ProjectSettings" / "ProjectVersion.txt").read_text(encoding="utf-8")
if "m_EditorVersion:" not in version_text:
    raise SystemExit("ProjectVersion.txt does not declare an Editor version.")

android_gradle = (PLUGIN / "build.gradle").read_text(encoding="utf-8")
for marker in ('namespace "com.appquest3s.media"', "com.android.library", "unity.compileSdkVersion", "unity.javaCompatabilityVersion", "proguard-rules.pro"):
    if marker not in android_gradle:
        raise SystemExit(f"Android library build.gradle is missing: {marker}")

android_manifest = PLUGIN / "src" / "main" / "AndroidManifest.xml"
try:
    ET.parse(android_manifest)
except ET.ParseError as exc:
    raise SystemExit(f"Invalid Android plugin manifest: {exc}") from exc

editor_builder = (PROJECT / "Assets" / "App" / "Editor" / "StarterSceneBuilder.cs").read_text(encoding="utf-8")
for marker in (
    "AndroidSdkVersions.AndroidApiLevel32",
    "AndroidSdkVersions.AndroidApiLevel34",
    'PlayerSettings.bundleVersion = "0.1.0"',
    "PlayerSettings.Android.bundleVersionCode = 1",
    "UniversalRenderPipelineAsset.Create(rendererData)",
    "GraphicsSettings.defaultRenderPipeline = pipeline",
    "EnsureUrpConfigured();",
):
    if marker not in editor_builder:
        raise SystemExit(f"Starter scene builder is missing URP setup: {marker}")

app_bootstrap = (PROJECT / "Assets" / "App" / "Scripts" / "AppBootstrap.cs").read_text(encoding="utf-8")
required_app_markers = [
    "TrackedPoseDriver.TrackingType.RotationAndPosition",
    "UpdateType.UpdateAndBeforeRender",
    "HandleControllerBack",
    "InitializeMediaModule",
    "MediaFilePicker.OpenAudioPicker",
    "CreateButtonLabel(label, localPosition + new Vector3(0f, 0f, 0.035f))",
    "private WorldUiRaycaster _raycaster",
    "TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor)",
    "CreateOrbitalEnvironment();",
    "CreatePanelDecorations();",
    "CreateAmbientStarField(starMaterial);",
    "APONTE + GATILHO: SELECIONAR",
    "private void RecenterInterface()",
    'CreateButton("RECENTRALIZAR"',
    'Application.version',
    "RecenterInterface();",
    "private void CreateAmbientStarField(Material starMaterial)",
    "_starFieldRoot.rotation = Quaternion.LookRotation(forward, Vector3.up)",
    "private void RebuildEnvironment()",
    "RebuildEnvironment();",
    "private string GetInformationSummary()",
    "_informationText.text = GetInformationSummary();",
    "attempt < 12",
    "TryGetDisplayRefreshRate",
    "TryGetAppGPUTimeLastFrame",
    "TryGetDroppedFrameCount",
    'Resources.Load<Material>("AppBaseMaterial")',
    "private static string GetNetworkStatus()",
    "private static string GetSessionDuration()",
    "TEMPO DA SESSÃO",
    "_raycaster.Initialize(_trackingOrigin, _rayMaterial, HandleControllerBack, _settings.hapticsEnabled)",
    "_raycaster.SetHapticsEnabled(_settings.hapticsEnabled)",
]
for marker in required_app_markers:
    if marker not in app_bootstrap:
        raise SystemExit(f"AppBootstrap is missing expected integration: {marker}")

raycaster = (PROJECT / "Assets" / "App" / "Scripts" / "XR" / "WorldUiRaycaster.cs").read_text(encoding="utf-8")
button_script = (PROJECT / "Assets" / "App" / "Scripts" / "UI" / "WorldButton.cs").read_text(encoding="utf-8")
if "SetPointerHover(state.PointerId, true)" not in raycaster or "HashSet<int> _hoveringPointers" not in button_script:
    raise SystemExit("Dual-controller hover handling is missing.")
if "SendClickHaptic(device)" not in raycaster or "TryGetHapticCapabilities" not in raycaster:
    raise SystemExit("Optional controller haptic feedback is missing.")
if "SetPosition(1, rayEnd)" not in raycaster:
    raise SystemExit("Controller ray endpoint is not updated to the hit point.")

settings_model = (PROJECT / "Assets" / "App" / "Scripts" / "Persistence" / "AppSettings.cs").read_text(encoding="utf-8")
settings_store = (PROJECT / "Assets" / "App" / "Scripts" / "Persistence" / "SettingsStore.cs").read_text(encoding="utf-8")
if "public bool hapticsEnabled = true;" not in settings_model or "loadedSchemaVersion < 2" not in settings_store:
    raise SystemExit("Haptic preference default or settings migration is missing.")
if "schemaVersion = 2;" not in settings_model:
    raise SystemExit("App settings schema version was not advanced.")

media_player = (PROJECT / "Assets" / "App" / "Scripts" / "Media" / "LocalMediaPlayer.cs").read_text(encoding="utf-8")
if "compressed = true" not in media_player:
    raise SystemExit("Local audio should use compressed in-memory AudioClip mode.")
if "PlayNext();" not in media_player or "_trackEndHandled" not in media_player:
    raise SystemExit("Local playlist automatic advance logic is missing.")
for marker in ("PlayPrevious", "AdjustVolume", "SeekRelative", "public void Stop()"):
    if marker not in media_player:
        raise SystemExit(f"Local media controls are missing: {marker}")

if 'CreateButton("PARAR"' not in app_bootstrap:
    raise SystemExit("The immersive media interface is missing the stop button.")
for marker in ('CreateButton("-10S"', 'CreateButton("+10S"', "page != Page.MediaLibrary && page != Page.Media"):
    if marker not in app_bootstrap:
        raise SystemExit(f"Immersive media seeking/footer layout is missing: {marker}")
for marker in ("private void DrawMediaLibrary()", "case Page.MediaLibrary: DrawMediaLibrary(); break;",
               'CreateButton("ABRIR BIBLIOTECA"', "_mediaPlayer.SelectTrack(trackIndex)",
               "private static string ShortenTrackName"):
    if marker not in app_bootstrap:
        raise SystemExit(f"In-headset media library is missing: {marker}")
for marker in ("public int TrackCount => _tracks.Length;", "public int SelectedTrackIndex => _selectedIndex;",
               "public string GetTrackName(int index)", "public void SelectTrack(int index)"):
    if marker not in media_player:
        raise SystemExit(f"Local track library API is missing: {marker}")

media_java = (PLUGIN / "src" / "main" / "java" / "com" / "appquest3s" / "media" / "MediaPickerActivity.java").read_text(encoding="utf-8")
if "import com.unity3d.player.UnityPlayer;" in media_java:
    raise SystemExit("Android library should not compile against UnityPlayer directly.")

for marker in ("Intent.ACTION_OPEN_DOCUMENT", "maxImportBytes", "100L * 1024L * 1024L"):
    if marker not in media_java:
        raise SystemExit(f"Android media import is missing expected protection: {marker}")

print(f"Static project validation passed ({test_case_count} EditMode test cases discovered).")
print("Validated: required files, balanced C#/Java delimiters, Unity package JSON, EditMode test assembly and cases, Android Gradle namespace and manifest, Android API levels, floor tracking, controller hover and configurable haptics, URP, animated combined environment mesh, XR telemetry, local settings migration, audio playback and paginated in-headset media library.")
print("Not validated: C# compilation, Gradle/Android build, OpenXR runtime configuration, APK output, or Quest 3S hardware behavior.")
