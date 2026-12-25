using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using QuestApp;

namespace QuestApp.Editor
{
    public static class StarterSceneBuilder
    {
        private const string ScenePath = "Assets/App/Scenes/Main.unity";
        private const string OutputPath = "Builds/AppQuest3S.apk";
        private const string RenderingFolder = "Assets/App/Settings/Rendering";
        private const string ResourcesFolder = "Assets/App/Resources";
        private const string BaseMaterialPath = ResourcesFolder + "/AppBaseMaterial.mat";
        private const string RendererPath = RenderingFolder + "/QuestRenderer.asset";
        private const string PipelinePath = RenderingFolder + "/QuestURP.asset";

        private static void EnsureBaseMaterial()
        {
            if (!AssetDatabase.IsValidFolder(ResourcesFolder))
                AssetDatabase.CreateFolder("Assets/App", "Resources");

            Material baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(BaseMaterialPath);
            if (baseMaterial != null)
                return;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new System.InvalidOperationException(
                    "URP Lit shader was not found. Resolve the URP package before generating the Quest project.");

            baseMaterial = new Material(shader)
            {
                name = "App Base Material"
            };

            AssetDatabase.CreateAsset(baseMaterial, BaseMaterialPath);
            EditorUtility.SetDirty(baseMaterial);
        }

        [MenuItem("App Quest 3S/Configure URP for Quest")]
        public static void ConfigureUrpForQuest()
        {
            EnsureUrpConfigured();
            EditorUtility.DisplayDialog(
                "App Quest 3S",
                "URP foi configurado como pipeline padrão. Revise os ajustes XR e o Project Setup Tool da Meta antes de compilar.",
                "OK");
        }

        private static UniversalRenderPipelineAsset EnsureUrpConfigured()
        {
            if (!AssetDatabase.IsValidFolder("Assets/App/Settings"))
                AssetDatabase.CreateFolder("Assets/App", "Settings");

            if (!AssetDatabase.IsValidFolder(RenderingFolder))
                AssetDatabase.CreateFolder("Assets/App/Settings", "Rendering");

            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                rendererData.name = "Quest Renderer";
                AssetDatabase.CreateAsset(rendererData, RendererPath);
            }

            UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(rendererData);
                pipeline.name = "Quest URP";
                pipeline.supportsHDR = false;
                pipeline.msaaSampleCount = 2;
                pipeline.renderScale = 1f;
                pipeline.shadowDistance = 0f;
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            EnsureBaseMaterial();

            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            EditorUtility.SetDirty(rendererData);
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return pipeline;
        }

        [MenuItem("App Quest 3S/Generate Starter Scene")]
        public static void GenerateStarterScene()
        {
            EnsureUrpConfigured();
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

            ConfigureAndroidPlayerSettings();

            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog(
                "App Quest 3S",
                "Cena inicial criada e adicionada às Build Settings. Configure OpenXR para Android antes de gerar o APK.",
                "OK");
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.productName = "App Quest 3S";
            PlayerSettings.companyName = "App Quest 3S";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.saycat.appquest3s");
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        }

        [MenuItem("App Quest 3S/Build Android APK")]
        public static void BuildAndroidApk()
        {
            EnsureUrpConfigured();
            ConfigureAndroidPlayerSettings();

            string[] scenes = System.Array.ConvertAll(
                System.Array.FindAll(EditorBuildSettings.scenes, scene => scene.enabled),
                scene => scene.path);

            if (scenes.Length == 0)
            {
                EditorUtility.DisplayDialog("App Quest 3S", "Gere primeiro a cena inicial pelo menu App Quest 3S.", "OK");
                return;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                bool switched = EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
                if (!switched)
                {
                    EditorUtility.DisplayDialog(
                        "App Quest 3S",
                        "Não foi possível mudar o alvo ativo para Android. Ative Meta Quest/Android em Build Profiles e tente novamente.",
                        "OK");
                    return;
                }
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
