using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class ShowcaseCapture
{
    private const string ScenePath = "Assets/Scenes/CarScene2.unity";
    private const string RequestKey = "ShowcaseCapture.Requested";
    private const string PrefixKey = "ShowcaseCapture.Prefix";
    private const string StartTimeKey = "ShowcaseCapture.StartTime";
    private const double CaptureDelaySeconds = 6.0;

    static ShowcaseCapture()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

        if (SessionState.GetBool(RequestKey, false))
        {
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }
    }

    [MenuItem("Tools/Showcase/Capture Baseline Run")]
    public static void CaptureBaselineRun()
    {
        BeginCapture("baseline");
    }

    [MenuItem("Tools/Showcase/Capture Enhanced Run")]
    public static void CaptureEnhancedRun()
    {
        BeginCapture("enhanced");
    }

    private static void BeginCapture(string prefix)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Showcase capture is already running.");
            return;
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Directory.CreateDirectory(GetOutputDirectory());

        SessionState.SetString(PrefixKey, prefix);
        SessionState.SetBool(RequestKey, true);
        SessionState.SetFloat(StartTimeKey, 0f);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (!SessionState.GetBool(RequestKey, false))
        {
            return;
        }

        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            SessionState.SetFloat(StartTimeKey, (float)EditorApplication.timeSinceStartup);
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            EditorApplication.update -= Tick;
            SessionState.SetBool(RequestKey, false);
            AssetDatabase.Refresh();
            Debug.Log("Showcase capture complete.");
        }
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying)
        {
            return;
        }

        var startTime = SessionState.GetFloat(StartTimeKey, 0f);
        if (startTime <= 0f || EditorApplication.timeSinceStartup - startTime < CaptureDelaySeconds)
        {
            return;
        }

        EditorApplication.update -= Tick;

        try
        {
            var prefix = SessionState.GetString(PrefixKey, "showcase");
            CaptureActiveCameras(prefix);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
        finally
        {
            EditorApplication.isPlaying = false;
        }
    }

    private static void CaptureActiveCameras(string prefix)
    {
        var cameras = UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
            .Where(camera => camera.isActiveAndEnabled)
            .OrderBy(camera => camera.targetDisplay)
            .ThenBy(camera => camera.name)
            .ToArray();

        if (cameras.Length == 0)
        {
            throw new InvalidOperationException("No active cameras were found in CarScene2.");
        }

        var outputDirectory = GetOutputDirectory();
        foreach (var camera in cameras)
        {
            var viewName = camera.targetDisplay == 0 ? "overview" : "chase";
            var path = Path.Combine(outputDirectory, $"{prefix}-{viewName}.png");
            CaptureCamera(camera, path);
            Debug.Log($"Captured {camera.name} to {path}");
        }
    }

    private static void CaptureCamera(Camera camera, string path)
    {
        const int width = 1280;
        const int height = 720;

        var renderTexture = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
        var previousTarget = camera.targetTexture;
        var previousActive = RenderTexture.active;

        try
        {
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;

            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
        }
        finally
        {
            camera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;
            RenderTexture.ReleaseTemporary(renderTexture);
        }
    }

    private static string GetOutputDirectory()
    {
        return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "docs", "images"));
    }
}
