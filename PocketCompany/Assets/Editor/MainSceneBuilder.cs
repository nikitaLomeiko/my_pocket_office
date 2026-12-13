using System.IO;
using PocketCompany.Core;
using PocketCompany.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PocketCompany.EditorTools
{
    public static class MainSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string ResourcesRoot = "Assets/Resources";

        [MenuItem("PocketCompany/Build Everything")]
        public static void BuildEverything()
        {
            ReimportArt();
            ConfigurePlayer();
            BuildScene();
        }

        [MenuItem("PocketCompany/Reimport Art")]
        public static void ReimportArt()
        {
            AssetDatabase.ImportAsset(
                ResourcesRoot,
                ImportAssetOptions.ForceUpdate | ImportAssetOptions.ImportRecursive);

            Debug.Log("Art reimported with pixel rules.");
        }

        [MenuItem("PocketCompany/Build Main Scene")]
        public static void BuildScene()
        {
            Directory.CreateDirectory("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camera = Camera.main;

            if (camera == null)
            {
                var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
                camera = cameraObject.AddComponent<Camera>();
            }

            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.12f, 0.2f);

            if (Object.FindAnyObjectByType<Light>() == null)
            {
                var lightObject = new GameObject("Sun");
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
                lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }

            var loopObject = new GameObject("GameLoop");
            loopObject.AddComponent<GameLoop>();
            loopObject.AddComponent<GameHud>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();

            Debug.Log($"Main scene built at {ScenePath}");
        }

        private static void ConfigurePlayer()
        {
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.productName = "My Pocket Company";
        }
    }
}
