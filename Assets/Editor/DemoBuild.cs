using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class DemoBuild
{
    public static void Build()
    {
        if (LetterRun.Levels.Length != 8 || LetterRun.Levels.SelectMany(words => words).Distinct().Count() != 14)
            throw new InvalidOperationException("Expected eight stages and fourteen unique words.");
        if (!LetterRun.Matches("APPLE", "APPLE") || LetterRun.Matches("APLE", "APPLE") ||
            LetterRun.Matches("APLPE", "APPLE"))
            throw new InvalidOperationException("Spelling validation failed.");
        foreach (string word in LetterRun.Levels.SelectMany(words => words))
        {
            int pixels = 0;
            PixelClue.Draw(word, 0, 0, 1, (_, _, _, _, _) => pixels++);
            if (pixels < 12 || word.Length > 8) throw new InvalidOperationException(word);
        }

        const string scenePath = "Assets/Scenes/LetterRun.unity";
        Directory.CreateDirectory("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.17f, 0.24f);
        camera.gameObject.AddComponent<AudioListener>();
        new GameObject("LetterRun").AddComponent<LetterRun>();
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        PlayerSettings.productName = "LetterRun";
        PlayerSettings.companyName = "LetterRun Study";
        PlayerSettings.defaultScreenWidth = 960;
        PlayerSettings.defaultScreenHeight = 600;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[] { scenePath }, Path.GetFullPath("../LetterRun-Windows/LetterRun.exe"),
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new InvalidOperationException("Windows build failed: " + report.summary.result);
        Debug.Log("LetterRun verified and built. Bytes: " + report.summary.totalSize);
    }
}
