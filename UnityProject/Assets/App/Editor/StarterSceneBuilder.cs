using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using QuestApp;

namespace QuestApp.Editor
{
    public static class StarterSceneBuilder
    {
        private const string ScenePath = "Assets/App/Scenes/Main.unity";
        private const string OutputPath = "Builds/AppQuest3S.apk";

        [MenuItem("App Quest 3S/Generate Starter Scene")]
        public static void GenerateStarterScene()
        {
            Directory.CreateDirectory("Assets/App/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject bootstrap = new GameObject("App Bootstrap");
            bootstrap.AddComponent<AppBootstrap>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                EditorUtility.DisplayDialog("App Quest 3S", "Não foi possível salvar a cena inicial.", "OK");
                return;
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            PlayerSettings.productName = "App Quest 3S";
            PlayerSettings.companyName = "App Quest 3S";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.saycat.appquest3s");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog(
                "App Quest 3S",
                "Cena inicial criada e adicionada às Build Settings. Configure OpenXR para Android antes de gerar o APK.",
                "OK");
        }

        [MenuItem("App Quest 3S/Build Android APK")]
        public static void BuildAndroidApk()
        {
            string[] scenes = System.Array.ConvertAll(
                System.Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled),
                scene => scene.path);

            if (scenes.Length == 0)
            {
                EditorUtility.DisplayDialog("App Quest 3S", "Gere primeiro a cena inicial pelo menu App Quest 3S.", "OK");
                return;
            }

            Directory.CreateDirectory("Builds");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
                EditorUtility.DisplayDialog("App Quest 3S", "APK gerado em " + OutputPath, "OK");
            else
                EditorUtility.DisplayDialog("App Quest 3S", "A compilação não foi concluída. Resultado: " + summary.result + ". Consulte o Console do Unity.", "OK");
        }
    }
}
