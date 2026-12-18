using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shahanshah
{
    public static class AndroidBuild
    {
        public static void Run()
        {
            try
            {
                const string scenePath = "Assets/Pass.unity";
                var scene = EditorSceneManager.OpenScene(scenePath);
                if (scene.rootCount != 1 || scene.GetRootGameObjects()[0].GetComponent<PassGame>() == null)
                    throw new InvalidOperationException("Pass scene is missing its controller");
                var shader = Resources.Load<Shader>("Sandstone");
                if (!shader || ShaderUtil.ShaderHasError(shader) || !Resources.Load<TextAsset>("Persian"))
                    throw new InvalidOperationException("Missing UI or invalid shader");

                var android = NamedBuildTarget.Android;
                PlayerSettings.productName = "شاهنشاه";
                PlayerSettings.companyName = "Shahanshah";
                PlayerSettings.bundleVersion = "0.1.0";
                PlayerSettings.Android.bundleVersionCode = 1;
                PlayerSettings.SetApplicationIdentifier(android, "com.miladmahmoudinia.shahanshah.preview");
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
                PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
                PlayerSettings.Android.useCustomKeystore = false;
                EditorUserBuildSettings.buildAppBundle = false;
                Directory.CreateDirectory("build/Android");
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                    scenes = new[] {scenePath},
                    locationPathName = "build/Android/Shahanshah-0.1.0.apk",
                    target = BuildTarget.Android, options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new Exception("Build failed with " + report.summary.totalErrors + " errors");
                EditorApplication.Exit(0);
            }
            catch(Exception error)
            {
                Debug.LogException(error);
                EditorApplication.Exit(1);
            }
        }
    }
}
