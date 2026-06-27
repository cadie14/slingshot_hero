using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor tool to auto-generate all scenes for the Pinball Hero game.
/// Usage: Unity menu → PinballHero → Setup All Scenes
/// </summary>
public class PinballHeroSetup : Editor
{
    [MenuItem("PinballHero/Setup All Scenes")]
    public static void SetupAllScenes()
    {
        // Ensure Tags exist
        AddTag("Enemy");

        // Create scenes
        CreateHomeScene();
        CreateLevelSelectScene();
        CreateGameScene();

        // Add scenes to build settings
        SetupBuildSettings();

        Debug.Log("[PinballHero] All scenes created successfully! Build settings updated.");
        Debug.Log("[PinballHero] You can now play starting from HomeScene.");
    }

    [MenuItem("PinballHero/Create Home Scene Only")]
    public static void CreateHomeScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Find Main Camera and setup
        var cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 4.8f;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
        }

        // Add bootstrap
        GameObject bootstrap = new GameObject("HomeBootstrap");
        bootstrap.AddComponent<HomeSceneBootstrap>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/HomeScene.unity");
        Debug.Log("[PinballHero] HomeScene created.");
    }

    [MenuItem("PinballHero/Create Level Select Scene Only")]
    public static void CreateLevelSelectScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 4.8f;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
        }

        GameObject bootstrap = new GameObject("LevelSelectBootstrap");
        bootstrap.AddComponent<LevelSelectBootstrap>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/LevelSelectScene.unity");
        Debug.Log("[PinballHero] LevelSelectScene created.");
    }

    [MenuItem("PinballHero/Create Game Scene Only")]
    public static void CreateGameScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Remove default directional light (we'll control lighting ourselves)
        var light = GameObject.Find("Directional Light");
        if (light != null) DestroyImmediate(light);

        var cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 4.8f;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.backgroundColor = new Color(0.1f, 0.1f, 0.15f);
        }

        // GameSceneSetup (handles walls, enemies, ball)
        GameObject setupObj = new GameObject("GameSetup");
        setupObj.AddComponent<GameSceneSetup>();

        // GameUI Bootstrap (handles HUD, panels)
        GameObject uiObj = new GameObject("GameUIBootstrap");
        uiObj.AddComponent<GameUIBootstrap>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameScene.unity");
        Debug.Log("[PinballHero] GameScene created.");
    }

    private static void SetupBuildSettings()
    {
        EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/HomeScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/LevelSelectScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
        };
        EditorBuildSettings.scenes = scenes;
    }

    private static void AddTag(string tag)
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");

        // Check if tag already exists
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                return;
        }

        // Add tag
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }
}
