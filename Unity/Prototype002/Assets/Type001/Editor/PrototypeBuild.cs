using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;
using System;
using Type001;

public static class PrototypeBuild
{
    const string Menu="Assets/Type001/MainMenu.unity", Arena="Assets/Type001/TestingBattle.unity";
    [MenuItem("Type001/Create missing prototype scenes")]
    public static void Prepare()
    {
        foreach(string path in new[]{Menu,Arena}) {
            if(File.Exists(path))continue;
            var old=SceneManager.GetActiveScene();
            var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            SceneManager.SetActiveScene(s);
            var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));
            camera.tag="MainCamera";
            var c=camera.GetComponent<Camera>();
            c.clearFlags=CameraClearFlags.SolidColor;
            c.backgroundColor=new Color32(9,14,25,255);
            c.orthographic=true;
            new GameObject("Type001",typeof(Type001.Stage));
            if(!EditorSceneManager.SaveScene(s,path))throw new IOException(path);
            SceneManager.SetActiveScene(old);
            EditorSceneManager.CloseScene(s,true);
        }
        var others=EditorBuildSettings.scenes.Where(x=>x.path!=Menu&&x.path!=Arena);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Menu,true),new EditorBuildSettingsScene(Arena,true)}.Concat(others).ToArray();
        if(SceneManager.sceneCount==1&&!SceneManager.GetActiveScene().isDirty)
            EditorSceneManager.OpenScene(Menu);
        Debug.Log("B002 scenes ready");
    }
    [MenuItem("Type001/Build Windows")]
    public static void Build()
    {
        var destination=Path.GetFullPath("Build/Windows/Type001.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(destination));
        var report=BuildPipeline.BuildPlayer(new[]{Menu,Arena},destination,BuildTarget.StandaloneWindows64,BuildOptions.None);
        Debug.Log("B002 "+report.summary.result+" "+destination+" errors="+report.summary.totalErrors);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed");
    }
}