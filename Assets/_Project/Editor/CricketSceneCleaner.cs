#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MobileRacing.EditorScripts
{
    /// <summary>
    /// Automatically removes leftover racing showroom objects (Showroom_Pedestal, Vehicle_Preview_Placeholder)
    /// from MainMenu.unity in Edit Mode and replaces the background with the 3D Cricket Stadium.
    /// </summary>
    [InitializeOnLoad]
    public static class CricketSceneCleaner
    {
        static CricketSceneCleaner()
        {
            EditorApplication.delayCall += CleanMainMenuIfOpen;
        }

        [MenuItem("Tools/RealCricket/Clean MainMenu Scene")]
        public static void CleanMainMenuIfOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            Scene active = SceneManager.GetActiveScene();
            if (active.name != "MainMenu") return;

            bool changed = false;
            string[] oldObjects = { "Showroom_Pedestal", "Vehicle_Preview_Placeholder" };
            foreach (string objName in oldObjects)
            {
                GameObject go = GameObject.Find(objName);
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                    changed = true;
                }
            }

            if (GameObject.Find("MainMenu_Stadium_Background") == null)
            {
                GameObject bg = new GameObject("MainMenu_Stadium_Background");
                bg.AddComponent<MobileRacing.Cricket.CricketStadiumBuilder>();
                changed = true;
            }

            // Position Main Camera nicely over the Cricket Stadium
            Camera cam = Camera.main;
            if (cam != null && cam.transform.position.z > -10f)
            {
                cam.transform.position = new Vector3(0f, 14f, -26f);
                cam.transform.LookAt(new Vector3(0f, 2f, 12f));
                changed = true;
            }

            if (changed)
            {
                EditorSceneManager.MarkSceneDirty(active);
                EditorSceneManager.SaveScene(active);
                Debug.Log("<color=green>[CricketSceneCleaner]</color> Cleaned MainMenu.unity (removed pink racing pedestal & added 3D Cricket Stadium)!");
            }
        }
    }
}
#endif
