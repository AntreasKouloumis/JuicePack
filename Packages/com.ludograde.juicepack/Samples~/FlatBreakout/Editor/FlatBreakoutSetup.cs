using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LudoGrade.JuicePack.Lab.Editor
{
    /// <summary>Builds the Flat Breakout scene: an orthographic main camera and the game object.</summary>
    public static class FlatBreakoutSetup
    {
        private const string SceneFolder = "Assets/JuicePackLab";
        private const string ScenePath = SceneFolder + "/FlatBreakout.unity";

        [MenuItem("Tools/JuicePack Lab/Build Flat Breakout Scene")]
        public static void BuildScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Directory.CreateDirectory(SceneFolder);
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraObject = new("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.08f, 0.1f);
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            new GameObject("Flat Breakout").AddComponent<FlatBreakout>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log($"[JuicePack Lab] Built {ScenePath}. Press Play: move with the mouse or A and D, click or Space to launch, R to restart.");
        }
    }
}
