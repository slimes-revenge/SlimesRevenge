using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SlimesRevenge.Editor
{
    /// <summary>
    /// Batchmode builds (<c>scripts/build.sh</c>). Player settings live in
    /// <c>ProjectSettings/ProjectSettings.asset</c>; a build never rewrites them.
    /// </summary>
    public static class MobileBuilder
    {
        private const string AndroidOutput = "Build/Android/SlimesRevenge.apk";
        private const string IosOutput = "Build/iOS";
        private const string IosSimulatorOutput = "Build/iOS-Simulator";
        private const string OsxOutput = "Build/macOS/SlimesRevenge.app";

        public static void BuildAndroid()
        {
            Build(BuildTarget.Android, AndroidOutput);
        }

        /// <summary>Xcode project for a device (TestFlight, App Store): the project's iOS SDK setting.</summary>
        public static void BuildIOS()
        {
            Build(BuildTarget.iOS, IosOutput);
        }

        /// <summary>Xcode project for the iOS Simulator; the SDK setting is restored afterwards.</summary>
        public static void BuildIOSSimulator()
        {
            var sdk = PlayerSettings.iOS.sdkVersion;
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;
            try
            {
                Build(BuildTarget.iOS, IosSimulatorOutput);
            }
            finally
            {
                PlayerSettings.iOS.sdkVersion = sdk;
            }
        }

        /// <summary>Splash → Main menu (full cold start).</summary>
        public static void PlayInEditor()
        {
            RunConfig.Clear();
            PlayScene("Assets/Scenes/Splash.unity");
        }

        /// <summary>Game campaign with default cast (skips splash/menu).</summary>
        public static void PlayCampaign()
        {
            RunConfig.SetCampaign();
            PlayScene("Assets/Scenes/Game.unity");
        }

        /// <summary>Duel vs Bat with default water loadout (skips splash/menu).</summary>
        public static void PlayDuel()
        {
            RunConfig.SetDuel(CreatureKind.Bat, RunConfig.DefaultWaterLoadout());
            PlayScene("Assets/Scenes/Game.unity");
        }

        private static void PlayScene(string scene)
        {
            var opened = EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
            if (!opened.IsValid())
            {
                throw new InvalidOperationException($"Failed to open {scene}");
            }

            if (Camera.main == null && UnityEngine.Object.FindAnyObjectByType<Camera>() == null)
            {
                throw new InvalidOperationException(
                    $"Scene '{scene}' has no Camera — refusing Play Mode (would show 'No cameras rendering')."
                );
            }

            // The request lives in SessionState: a script reload after -executeMethod (the
            // startup refresh) would drop a delayCall and Play would never start.
            SessionState.SetBool(PendingPlayKey, true);
            WatchPlayMode();
        }

        private const string PendingPlayKey = "SlimesRevenge.PendingPlay";

        /// <summary>
        /// Every script reload drops editor subscriptions, so they are made again on each
        /// domain load: a pending Play request is resumed, and entering Play Mode prints the
        /// ready line <c>scripts/play.sh</c> waits for.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void WatchPlayMode()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            EditorApplication.update -= EnterPlayWhenIdle;
            if (SessionState.GetBool(PendingPlayKey, false))
            {
                EditorApplication.update += EnterPlayWhenIdle;
            }
        }

        private static void EnterPlayWhenIdle()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            EditorApplication.update -= EnterPlayWhenIdle;
            SessionState.EraseBool(PendingPlayKey);
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.isPlaying = true;
            }
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode)
            {
                return;
            }

            var cam = Camera.main ?? UnityEngine.Object.FindAnyObjectByType<Camera>();
            var scene = SceneManager.GetActiveScene().path;
            if (cam == null || !cam.enabled || !cam.gameObject.activeInHierarchy)
            {
                Debug.LogError(
                    $"[Play] No active camera in '{scene}'. Game view will show 'No cameras rendering'."
                );
                return;
            }

            Debug.Log(
                $"[Play] OK camera '{cam.name}' in '{scene}' (display {cam.targetDisplay}, enabled)."
            );

            // Game boots signal from WorldView ([PlayReady] Duel|Campaign). Menu cold-start here.
            if (scene.EndsWith("Splash.unity", StringComparison.Ordinal) || scene.EndsWith("Main.unity", StringComparison.Ordinal))
            {
                Debug.Log("[PlayReady] Splash");
            }
        }

        public static void BuildOSX()
        {
            Build(BuildTarget.StandaloneOSX, OsxOutput);
        }

        private static void Build(BuildTarget target, string outputPath)
        {
            var scenes = EditorBuildSettings
                .scenes.Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                throw new InvalidOperationException("No enabled scenes in Build Settings.");
            }

            var absoluteOutput = Path.GetFullPath(
                Path.Combine(Directory.GetCurrentDirectory(), outputPath)
            );
            var outputDirectory =
                target == BuildTarget.iOS ? absoluteOutput : Path.GetDirectoryName(absoluteOutput);
            Directory.CreateDirectory(outputDirectory ?? "Build");

            if (target == BuildTarget.Android)
            {
                EditorUserBuildSettings.buildAppBundle = false;
                EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = absoluteOutput,
                target = target,
                options = BuildOptions.CompressWithLz4,
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"{target} build failed: {report.summary.result} ({report.summary.totalErrors} errors)"
                );
            }

            Debug.Log($"{target} build succeeded: {absoluteOutput}");
        }
    }
}
