using System.IO;
using SlotGame.Bootstrap;
using SlotGame.Reels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SlotGame.EditorTools
{
    /// <summary>
    /// One-click project setup and WebGL build:
    ///   Slot Game > 1. Build Scene and Prefabs   (creates Assets/Scenes/Main.unity + prefabs + animation profile)
    ///   Slot Game > 2. Build WebGL               (outputs to /Build/WebGL, as required by the brief)
    /// Also callable headless: Unity -batchmode -quit -projectPath . -executeMethod SlotGame.EditorTools.SlotGameEditorTools.BuildWebGL
    /// </summary>
    public static class SlotGameEditorTools
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string ProfilePath = "Assets/Animations/ReelAnimationProfile.asset";
        private const string PrefabFolder = "Assets/Prefabs";
        private const string WebGLOutput = "Build/WebGL";

        [MenuItem("Slot Game/1. Build Scene and Prefabs", priority = 1)]
        public static void BuildSceneAndPrefabs()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var profile = AssetDatabase.LoadAssetAtPath<ReelAnimationProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<ReelAnimationProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var controller = GameBootstrap.Build(profile);

            // Save reusable pieces as prefabs and keep the scene instances linked to them.
            Directory.CreateDirectory(PrefabFolder);
            var canvas = GameObject.Find("SlotGameCanvas").transform;
            SaveAsPrefab(canvas.Find("Reel_1").gameObject, "Reel");
            SaveAsPrefab(canvas.Find("Popup").gameObject, "MessagePopup");
            SaveAsPrefab(canvas.Find("PayTable").gameObject, "PayTablePanel");
            SaveAsPrefab(canvas.Find("HUD").gameObject, "HUD");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Selection.activeObject = controller.gameObject;
            Debug.Log("[SlotGame] Scene, prefabs and animation profile created. Press Play or run 'Slot Game > 2. Build WebGL'.");
        }

        private static void SaveAsPrefab(GameObject go, string name)
        {
            string path = $"{PrefabFolder}/{name}.prefab";
            bool wasActive = go.activeSelf;
            go.SetActive(true);
            PrefabUtility.SaveAsPrefabAssetAndConnect(go, path, InteractionMode.AutomatedAction);
            go.SetActive(wasActive);
        }

        [MenuItem("Slot Game/2. Build WebGL", priority = 2)]
        public static void BuildWebGL()
        {
            if (!File.Exists(ScenePath)) BuildSceneAndPrefabs();

            PlayerSettings.companyName = "Ayushman Jha";
            PlayerSettings.productName = "Lucky Slots";
            // Uncompressed output runs on any static host (GitHub Pages, itch.io, a plain local server).
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = WebGLOutput,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[SlotGame] WebGL build finished: {report.summary.result}, {report.summary.totalSize / (1024 * 1024f):0.0} MB -> {WebGLOutput}");
            if (!Application.isBatchMode) EditorUtility.RevealInFinder(WebGLOutput);
        }
    }

    /// <summary>Imports the art pack in Resources/SlotAssets as crisp UI sprites (no power-of-two squashing).</summary>
    public class SlotAssetImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').Contains("/Resources/SlotAssets/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
