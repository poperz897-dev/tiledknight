using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class TileKnightProjectSetup
{
    private const string ScenePath = "Assets/Scenes/Main.unity";

    static TileKnightProjectSetup()
    {
        EditorApplication.delayCall += EnsureStarterScene;
    }

    private static void EnsureStarterScene()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureStarterScene;
            return;
        }

        AddSceneToBuildSettings();

        // Never overwrite a scene the user has already started editing.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            return;

        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single);

        GameObject worldObject = new GameObject("TileKnight World");
        TileKnightWorld world = worldObject.AddComponent<TileKnightWorld>();
        world.width = 20;
        world.height = 20;
        world.tileSize = 1f;
        world.useReferenceDepth = true;
        world.maxDepth = 3;
        world.seed = 7;
        world.referenceStartX = -32;
        world.referenceStartZ = -19;
        world.paintHeight = 0.2f;
        world.outlineWidth = 0.035f;
        world.paintColor = new Color(190f / 255f, 214f / 255f, 120f / 255f, 1f);
        world.tileColor = Color.black;
        world.outlineColor = Color.white;
        world.RebuildWorld();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        camera.fieldOfView = 22f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 500f;
        camera.allowHDR = false;
        camera.allowMSAA = false;

        const float pitchDegrees = 44f;
        const float cameraDistance = 48f;
        float pitchRadians = pitchDegrees * Mathf.Deg2Rad;
        cameraObject.transform.position = new Vector3(
            0f,
            Mathf.Sin(pitchRadians) * cameraDistance,
            -Mathf.Cos(pitchRadians) * cameraDistance);
        cameraObject.transform.LookAt(Vector3.zero, Vector3.up);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings();
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = worldObject;
    }

    private static void AddSceneToBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes =
            new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        foreach (EditorBuildSettingsScene entry in scenes)
        {
            if (entry.path == ScenePath)
                return;
        }

        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
