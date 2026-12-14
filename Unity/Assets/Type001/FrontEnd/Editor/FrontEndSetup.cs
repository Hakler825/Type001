using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace SinMage.Type001.FrontEnd.Editor
{
    public static class FrontEndSetup
    {
        private const string Root = "Assets/Type001/FrontEnd";
        private const string Generated = Root + "/Generated";
        private const string ScenePath = Generated + "/Type001Startup.unity";

        [MenuItem("Type001/Create or Open Startup Scene")]
        public static void CreateOrOpen()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }

            if (!AssetDatabase.IsValidFolder(Generated)) AssetDatabase.CreateFolder(Root, "Generated");
            string panelPath = Generated + "/FrontEndPanel.asset";
            var settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelPath);
            if (settings == null)
            {
                settings = ScriptableObject.CreateInstance<PanelSettings>();
                settings.name = "Type001 Front End";
                settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                settings.referenceResolution = new Vector2Int(1920, 1080);
                settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                settings.match = 0.5f;
                settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/FrontEndTheme.tss");
                if (settings.themeStyleSheet == null)
                {
                    Object.DestroyImmediate(settings);
                    Debug.LogError("Type001: FrontEndTheme.tss is missing. Import the entire Assets/Type001 folder.");
                    return;
                }
                AssetDatabase.CreateAsset(settings, panelPath);
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.039f, 0.043f, 0.071f);
            cameraObject.AddComponent<AudioListener>();
            var audio = cameraObject.AddComponent<AudioOutputController>();

            var ui = new GameObject("Type001 Front End");
            var document = ui.AddComponent<UIDocument>();
            document.panelSettings = settings;
            var controller = ui.AddComponent<FrontEndController>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("audioOutput").objectReferenceValue = audio;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = ui;
            Debug.Log("Type001 startup scene is ready. Press Play. To include it in a player build, use Type001 > Add Startup Scene to Build List.");
        }

        [MenuItem("Type001/Add Startup Scene to Build List")]
        public static void AddToBuildList()
        {
            if (!File.Exists(ScenePath))
            {
                Debug.LogError("Create the startup scene first with Type001 > Create or Open Startup Scene.");
                return;
            }
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
                if (scene.path != ScenePath) scenes.Add(scene);
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log("Type001 startup scene added first in the shared build scene list. In Unity 6, confirm your active Build Profile uses this list.");
        }
    }
}
