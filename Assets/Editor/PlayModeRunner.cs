using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TrainingTrack;

// Запускает проверку сцены в редакторе: открывает TrainingTrack, входит в Play,
// делает снимки Game view, вызывает LabChecks.CheckScene и завершает редактор.
public static class PlayModeRunner
{
    private static bool sceneOpening;
    private static int frame;
    private static int stage;

    public static void Run()
    {
        UnityEngine.Debug.Log("Runner: start");
        sceneOpening = true;
        EditorSceneManager.sceneOpened += OnSceneOpened;
        EditorSceneManager.OpenScene("Assets/Scenes/TrainingTrack.unity", OpenSceneMode.Single);
        UnityEngine.Debug.Log("Runner: scene opened");
    }

    private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
    {
        if (!sceneOpening) return;
        sceneOpening = false;
        UnityEngine.Debug.Log("Runner: scene opened handler, entering play");
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        UnityEngine.Debug.Log("Runner: entered play mode");
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        frame = 0;
        stage = 0;
        EditorApplication.update += Step;
    }

    private static void Shot(string name)
    {
        string folder = "DocsShots";
        if (!System.IO.Directory.Exists(folder))
            System.IO.Directory.CreateDirectory(folder);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder, name));
    }

    private static void Step()
    {
        frame++;

        // Стадия 0: несколько кадров на стартовую генерацию и снятие начального вида.
        if (stage == 0 && frame >= 20)
        {
            stage = 1; frame = 0;
            Shot("01-lr6-track-view.png");
            return;
        }

        // Стадия 1: поворот камеры как при удержании A, затем снимок.
        if (stage == 1 && frame < 90)
        {
            var orbit = UnityEngine.Object.FindFirstObjectByType<OrbitCamera>();
            if (orbit != null) orbit.Step(1f, Time.deltaTime);
            return;
        }
        if (stage == 1 && frame >= 95)
        {
            stage = 2; frame = 0;
            Shot("03-lr6-rotated.png");
            return;
        }

        // Стадия 2: возврат вида, очистка группы и снимок пустой площадки.
        if (stage == 2 && frame >= 10)
        {
            var orbit = UnityEngine.Object.FindFirstObjectByType<OrbitCamera>();
            var spawner = UnityEngine.Object.FindFirstObjectByType<ObstacleSpawner>();
            if (orbit != null) orbit.ResetView();
            if (spawner != null) spawner.Clear();
            stage = 3; frame = 0;
            return;
        }
        if (stage == 3 && frame >= 15)
        {
            stage = 4; frame = 0;
            Shot("04-lr6-cleared.png");
            return;
        }

        // Стадия 4: открытая проверка сцены.
        if (stage == 4 && frame >= 10)
        {
            stage = 5;
            try { LabChecks.CheckScene(); }
            catch (Exception ex) { Debug.LogError("Runner: " + ex.Message); }
            EditorApplication.isPlaying = false;
            return;
        }

        if (stage == 5 && !EditorApplication.isPlaying)
        {
            EditorApplication.update -= Step;
            EditorApplication.Exit(0);
        }
    }
}
