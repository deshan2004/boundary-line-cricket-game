using UnityEngine;
using UnityEngine.SceneManagement;

namespace MobileRacing.UI
{
    /// <summary>
    /// Comprehensive UI navigation manager for RealDrive Racing 3D.
    /// Handles transitions across MainMenu, Garage, Racing, CircuitRace, StreetRace, and OpenWorld.
    /// </summary>
    public class SceneNavigation : MonoBehaviour
    {
        public const string SceneMainMenu = "MainMenu";
        public const string SceneCricketMatch = "CricketMatch";

        public void LoadMainMenuScene() => LoadSceneByName(SceneMainMenu);
        public void LoadCricketMatchScene() => LoadSceneByName(SceneCricketMatch);

        public static void LoadScene(string sceneName)
        {
            Debug.Log($"<color=green>[SceneNavigation]</color> Transitioning to scene: {sceneName}");
            try
            {
                SceneManager.LoadScene(sceneName);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[SceneNavigation] LoadScene by name '{sceneName}' exception: {ex.Message}. Trying with path...");
                string path = $"Assets/_Project/Scenes/{sceneName}.unity";
                SceneManager.LoadScene(path);
            }
        }

        private void LoadSceneByName(string sceneName) => LoadScene(sceneName);

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
