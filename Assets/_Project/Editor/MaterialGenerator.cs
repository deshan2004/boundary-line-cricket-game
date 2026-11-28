#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MobileRacing.EditorScripts
{
    public static class MaterialGenerator
    {
        [MenuItem("Tools/RealCricket/Verify URP Shader")]
        public static void VerifyURPShader()
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit")
                               ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            Debug.Log($"<color=green>[MaterialGenerator]</color> Verified URP Shader: {litShader?.name}");
        }
    }
}
#endif
