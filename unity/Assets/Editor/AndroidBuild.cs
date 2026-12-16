#nullable enable
using System;
using System.IO;
#if ADS_AND_SHOP
using SizzleStreet.Game;
#endif
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SizzleStreet.EditorTools
{
    /// <summary>Builds the app for trying it on an Android phone: menu "Sizzle Street", or -executeMethod from the command line.</summary>
    internal static class AndroidBuild
    {
        /// <summary>The app's permanent identity. It can be changed until the first upload to Google Play, never after.</summary>
        private const string AppId = "com.sizzlestreet.game";
        private const string OutputPath = "Builds/SizzleStreet-test.apk";

        [MenuItem("Sizzle Street/Build Android test app")]
        public static void BuildTestApk()
        {
            ApplySettings();
            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath)!);
            EditorUserBuildSettings.buildAppBundle = false; // .apk installs directly; Google Play wants .aab
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.CompressWithLz4HC,
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException("Android build failed: " + report.summary.result);
            Debug.Log("Test app ready: " + Path.GetFullPath(OutputPath) + " (" + new FileInfo(OutputPath).Length / (1024 * 1024) + " MB)");
        }

        private static void ApplySettings()
        {
            var android = NamedBuildTarget.Android;
            PlayerSettings.SetApplicationIdentifier(android, AppId);
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            // Landscape only, either way up.
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            SetIcons(android, AndroidPlatformIconKind.Adaptive, Icon("icon_background"), Icon("icon_foreground"), Icon("icon_monochrome"));
#if ADS_AND_SHOP
            SetAdMobAppId();
#endif
            AssetDatabase.SaveAssets();
        }

#if ADS_AND_SHOP
        /// <summary>The ad library reads the app id from its own settings file; the app crashes at start without it.</summary>
        private static void SetAdMobAppId()
        {
            const string path = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            if (settings == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                settings = ScriptableObject.CreateInstance("GoogleMobileAds.Editor.GoogleMobileAdsSettings");
                AssetDatabase.CreateAsset(settings, path);
            }
            var fields = new SerializedObject(settings);
            fields.FindProperty("adMobAndroidAppId").stringValue = AdIds.AndroidApp;
            fields.FindProperty("adMobIOSAppId").stringValue = AdIds.IosApp;
            fields.ApplyModifiedPropertiesWithoutUndo();
        }
#endif

        private static void SetIcons(NamedBuildTarget target, PlatformIconKind kind, params Texture2D[] layers)
        {
            var icons = PlayerSettings.GetPlatformIcons(target, kind);
            foreach (var icon in icons) icon.SetTextures(layers);
            PlayerSettings.SetPlatformIcons(target, kind, icons);
        }

        private static Texture2D Icon(string name)
        {
            var path = "Assets/Icons/" + name + ".png";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            return texture != null ? texture : throw new InvalidOperationException("Icon not found: " + path);
        }
    }
}
