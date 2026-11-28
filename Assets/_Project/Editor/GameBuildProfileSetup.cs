#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MobileRacing.EditorScripts
{
    /// <summary>
    /// Automatically configures Unity 6 Build Profiles and EditorBuildSettings
    /// ensuring all game scenes (MainMenu, Garage, Racing, CircuitRace, StreetRace, OpenWorld)
    /// are registered and can be loaded seamlessly via SceneManager.LoadScene.
    /// </summary>
    [InitializeOnLoad]
    public static class GameBuildProfileSetup
    {
        private static readonly string[] ScenePaths = new string[]
        {
            "Assets/_Project/Scenes/MainMenu.unity",
            "Assets/_Project/Scenes/CricketMatch.unity"
        };

        static GameBuildProfileSetup()
        {
            EditorApplication.delayCall += SynchronizeAllBuildScenes;
        }

        [MenuItem("Tools/RealDrive/Sync All Build Profiles & Scenes")]
        public static void SynchronizeAllBuildScenes()
        {
            var scenesList = new List<EditorBuildSettingsScene>();

            foreach (var path in ScenePaths)
            {
                var guid = AssetDatabase.AssetPathToGUID(path);
                if (!string.IsNullOrEmpty(guid))
                {
                    scenesList.Add(new EditorBuildSettingsScene(path, true));
                }
                else
                {
                    Debug.LogWarning($"[GameBuildProfileSetup] Scene path not found in AssetDatabase: {path}");
                }
            }

            var scenesArray = scenesList.ToArray();

            // 1. Sync global EditorBuildSettings
            EditorBuildSettings.scenes = scenesArray;

            // 2. Sync Unity 6 Active Build Profile
            try
            {
                BuildProfile activeProfile = BuildProfile.GetActiveBuildProfile();
                if (activeProfile != null)
                {
                    activeProfile.scenes = scenesArray;
                    EditorUtility.SetDirty(activeProfile);
                    Debug.Log($"<color=green>[GameBuildProfileSetup]</color> Synced {scenesArray.Length} scenes to Active Build Profile: {activeProfile.name}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[GameBuildProfileSetup] Active BuildProfile sync notice: {ex.Message}");
            }

            // 3. Sync all Build Profiles in project
            try
            {
                var allProfiles = BuildProfile.GetAllBuildProfiles();
                if (allProfiles != null)
                {
                    foreach (var profile in allProfiles)
                    {
                        if (profile != null)
                        {
                            profile.scenes = scenesArray;
                            EditorUtility.SetDirty(profile);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[GameBuildProfileSetup] All BuildProfiles sync notice: {ex.Message}");
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"<color=green>[GameBuildProfileSetup]</color> Successfully registered {scenesArray.Length} cricket scenes into Unity 6 Build Profiles!");
        }
    }
}
#endif
