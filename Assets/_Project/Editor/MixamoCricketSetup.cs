#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MobileRacing.EditorScripts
{
    /// <summary>
    /// Automatically builds the Mixamo AnimatorController and MixamoCricketer prefab
    /// into Assets/_Project/Resources/ from all FBX character & animation clips in Assets/Models/Mixamo/.
    /// Supports Idle, Running, Baseball Hit, Baseball Pitching, Goalkeeper Catch, and Diving Save.
    /// </summary>
    [InitializeOnLoad]
    public static class MixamoCricketSetup
    {
        private const string MixamoFolder = "Assets/Models/Mixamo";
        private const string ResourcesFolder = "Assets/_Project/Resources";
        private const string ControllerPath = "Assets/_Project/Resources/CricketerAnimatorController.controller";
        private const string PrefabPath = "Assets/_Project/Resources/MixamoCricketer.prefab";

        static MixamoCricketSetup()
        {
            EditorApplication.delayCall += EnsureMixamoAssets;
        }

        [MenuItem("Tools/RealCricket/Build Mixamo Animator & Prefab")]
        public static void EnsureMixamoAssets()
        {
            if (!Directory.Exists(MixamoFolder)) return;

            string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { MixamoFolder });
            if (fbxGuids.Length == 0) return;

            Directory.CreateDirectory(ResourcesFolder);

            GameObject characterModelAsset = null;
            AnimationClip idleClip = null;
            AnimationClip runClip = null;
            AnimationClip hitClip = null;
            AnimationClip pitchClip = null;
            AnimationClip catchClip = null;
            AnimationClip diveClip = null;

            foreach (string guid in fbxGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string lower = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();

                ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer != null)
                {
                    bool needsReimport = false;
                    if (importer.animationType != ModelImporterAnimationType.Human)
                    {
                        importer.animationType = ModelImporterAnimationType.Human;
                        needsReimport = true;
                    }

                    if (lower.Contains("run") || lower.Contains("idle") || lower.Contains("step up"))
                    {
                        var clips = importer.clipAnimations;
                        if (clips == null || clips.Length == 0) clips = importer.defaultClipAnimations;
                        if (clips != null && clips.Length > 0 && !clips[0].loopTime)
                        {
                            for (int c = 0; c < clips.Length; c++) clips[c].loopTime = true;
                            importer.clipAnimations = clips;
                            needsReimport = true;
                        }
                    }

                    if (needsReimport) importer.SaveAndReimport();
                }

                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go != null && go.GetComponentInChildren<SkinnedMeshRenderer>() != null)
                {
                    if (characterModelAsset == null || lower.Contains("step up") || lower.Contains("idle"))
                        characterModelAsset = go;
                }

                Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
                foreach (Object obj in subAssets)
                {
                    if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    {
                        if (lower.Contains("hit")) hitClip = clip;
                        else if (lower.Contains("pitch")) pitchClip = clip;
                        else if (lower.Contains("run")) runClip = clip;
                        else if (lower.Contains("diving") && diveClip == null) diveClip = clip;
                        else if (lower.Contains("catch") && catchClip == null) catchClip = clip;
                        else if (lower.Contains("idle") || lower.Contains("step up")) idleClip = clip;
                        else if (idleClip == null) idleClip = clip;
                    }
                }
            }

            // Build AnimatorController with all Mixamo states
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            controller.AddParameter("IsRunning", AnimatorControllerParameterType.Bool);
            controller.AddParameter("BatHit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("BowlPitch", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dive", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Catch", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState idleState = sm.AddState("Idle");
            idleState.motion = idleClip;
            sm.defaultState = idleState;

            AnimatorState runState = sm.AddState("Running");
            runState.motion = runClip != null ? runClip : idleClip;

            AnimatorState hitState = sm.AddState("Baseball Hit");
            hitState.motion = hitClip != null ? hitClip : idleClip;

            AnimatorState pitchState = sm.AddState("Baseball Pitching");
            pitchState.motion = pitchClip != null ? pitchClip : (hitClip != null ? hitClip : idleClip);

            AnimatorState diveState = sm.AddState("Diving Save");
            diveState.motion = diveClip != null ? diveClip : idleClip;

            AnimatorState catchState = sm.AddState("Keeper Catch");
            catchState.motion = catchClip != null ? catchClip : idleClip;

            // Transitions
            var toRun = idleState.AddTransition(runState);
            toRun.AddCondition(AnimatorConditionMode.If, 0, "IsRunning");
            toRun.duration = 0.12f;

            var toIdle = runState.AddTransition(idleState);
            toIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsRunning");
            toIdle.duration = 0.15f;

            AddTriggerState(sm, hitState, idleState, "BatHit", 0.08f);
            AddTriggerState(sm, pitchState, idleState, "BowlPitch", 0.10f);
            AddTriggerState(sm, diveState, idleState, "Dive", 0.08f);
            AddTriggerState(sm, catchState, idleState, "Catch", 0.08f);

            // Create MixamoCricketer Prefab in Resources/
            if (characterModelAsset != null)
            {
                GameObject instance = Object.Instantiate(characterModelAsset);
                Animator anim = instance.GetComponent<Animator>() ?? instance.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                anim.applyRootMotion = false;

                PrefabUtility.SaveAsPrefabAsset(instance, PrefabPath);
                Object.DestroyImmediate(instance);
                Debug.Log($"<color=green>[MixamoCricketSetup]</color> Built MixamoCricketer.prefab & Controller (Idle={idleClip?.name}, Hit={hitClip?.name}, Pitch={pitchClip?.name}, Catch={catchClip?.name}, Dive={diveClip?.name})");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void AddTriggerState(AnimatorStateMachine sm, AnimatorState targetState, AnimatorState idleState, string triggerName, float duration)
        {
            var anyToState = sm.AddAnyStateTransition(targetState);
            anyToState.AddCondition(AnimatorConditionMode.If, 0, triggerName);
            anyToState.duration = duration;

            var backToIdle = targetState.AddTransition(idleState);
            backToIdle.hasExitTime = true;
            backToIdle.exitTime = 0.90f;
            backToIdle.duration = 0.15f;
        }
    }
}
#endif
