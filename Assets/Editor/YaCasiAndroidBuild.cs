using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Compilación reproducible del APK de depuración (instalación directa, sin Google Play ni AAB).
// Menú: Ya Casi > Android > Configurar y compilar APK.  No altera la compilación WebGL ni EditorBuildSettings.
public static class YaCasiAndroidBuild
{
    // Identificador del paquete Android. Cámbialo aquí si el equipo define otro.
    const string ApplicationId = "com.yacasi.juego";
    const string DefaultOutput = "Builds/Android/YaCasi.apk";

    // Escenas de la versión final: menú y los cuatro niveles de la campaña.
    static readonly string[] Scenes =
    {
        "Assets/Scenes/MenuPrincipal.unity",
        "Assets/Scenes/Nivel01_CaosDelCasillero.unity",
        "Assets/Scenes/Nivel02_MaratonEnLaBiblioteca.unity",
        "Assets/Scenes/Nivel03_LaRutaDeEntrega.unity",
        "Assets/Scenes/Nivel04_ElCallejon.unity"
    };

    [MenuItem("Ya Casi/Android/Configurar y compilar APK")]
    public static void BuildFromMenu() => Build();

    [MenuItem("Ya Casi/Android/Solo configurar (sin compilar)")]
    public static void ConfigureOnly() { Configure(); Debug.Log("YA_CASI_ANDROID_CONFIG_OK"); }

    // También se puede llamar con: Unity.exe -batchmode -quit -projectPath . -executeMethod YaCasiAndroidBuild.Build
    public static void Build()
    {
        foreach (var scene in Scenes)
            if (!File.Exists(scene)) throw new InvalidOperationException("Falta la escena: " + scene);

        Configure();

        string output = Environment.GetEnvironmentVariable("YA_CASI_ANDROID_OUTPUT");
        if (string.IsNullOrWhiteSpace(output)) output = DefaultOutput;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = Scenes,
            locationPathName = output,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        });

        var summary = report.summary;
        string result = $"Resultado: {summary.result}\nErrores: {summary.totalErrors}\nAdvertencias: {summary.totalWarnings}\n" +
                        $"Bytes: {summary.totalSize}\nDuración: {summary.totalTime}\nUnity: {Application.unityVersion}\nSalida: {Path.GetFullPath(output)}\n";
        File.WriteAllText(Path.ChangeExtension(output, ".build-result.txt"), result);
        if (summary.result != BuildResult.Succeeded) throw new Exception("Falló la compilación Android: " + summary.result);
        Debug.Log("YA_CASI_ANDROID_BUILD_OK: " + Path.GetFullPath(output));
        EditorUtility.RevealInFinder(output);
    }

    static void Configure()
    {
        var android = NamedBuildTarget.Android;
        PlayerSettings.SetApplicationIdentifier(android, ApplicationId);
        PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.useCustomKeystore = false;   // firma de depuración automática de Unity
        EditorUserBuildSettings.buildAppBundle = false;     // APK, no AAB
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

        // Horizontal en ambos sentidos; el juego se diseñó a 1920x1080.
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
    }
}
