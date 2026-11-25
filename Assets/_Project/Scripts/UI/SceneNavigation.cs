using UnityEngine;
using UnityEngine.SceneManagement;

namespace MobileRacing.UI
{
    /// <summary>
    /// Lightweight UI navigation manager for mobile menus and scene transitions.
    /// </summary>
    public class SceneNavigation : MonoBehaviour
    {
        public const string SceneMainMenu = "MainMenu";
        public const string SceneRacing = "Racing";

        public void LoadRacingScene()
        {
            Debug.Log("<color=green>[SceneNavigation]</color> Loading Racing scene...");
            SceneManager.LoadScene(SceneRacing);
        }

        public void LoadMainMenuScene()
        {
            Debug.Log("<color=green>[SceneNavigation]</color> Loading MainMenu scene...");
            SceneManager.LoadScene(SceneMainMenu);
        }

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
