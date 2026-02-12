#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProcMo.Editor
{
    public static class CreateSampleScenes
    {
        [MenuItem("ProcMo/Samples/Create Walk & Music Scenes")]
        public static void CreateScenes()
        {
            CreateSamplesFolder();
            CreateAgentPrefab();
            CreateWalkToTargetScene();
            CreateMusicDanceScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("ProcMo", "Sample scenes and prefab created under Assets/ProcMo/Samples/", "OK");
        }

        static void CreateSamplesFolder()
        {
            if (!AssetDatabase.IsValidFolder("Assets/ProcMo/Samples"))
            {
                AssetDatabase.CreateFolder("Assets/ProcMo", "Samples");
                AssetDatabase.CreateFolder("Assets/ProcMo/Samples", "Prefabs");
            }
        }

        static void CreateAgentPrefab()
        {
            var agentGO = new GameObject("Agent");
            agentGO.transform.position = Vector3.up * 1.0f;
            // add components
            var anim = agentGO.AddComponent<Animator>();
            var gait = agentGO.AddComponent<ProcMo.Runtime.Gait.GaitGenerator>();
            var profile = ScriptableObject.CreateInstance<ProcMo.Runtime.Gait.GaitProfile>();
            profile.stepFrequency = 1.0f;
            profile.stepHeight = 0.12f;
            AssetDatabase.CreateAsset(profile, "Assets/ProcMo/Samples/GaitProfile.asset");
            gait.profile = profile;
            var loco = agentGO.AddComponent<ProcMo.Runtime.Locomotion.LocomotionController>();
            loco.gait = gait;
            var ik = agentGO.AddComponent<ProcMo.Runtime.IK.FootIKHandler>();
            ik.gait = gait;
            var audioDance = agentGO.AddComponent<ProcMo.Runtime.Audio.AudioDanceController>();
            audioDance.source = agentGO.GetComponent<AudioSource>();

            // ensure Prefabs folder exists
            if (!AssetDatabase.IsValidFolder("Assets/ProcMo/Samples/Prefabs"))
                AssetDatabase.CreateFolder("Assets/ProcMo/Samples", "Prefabs");

            PrefabUtility.SaveAsPrefabAsset(agentGO, "Assets/ProcMo/Samples/Prefabs/Agent.prefab");
            Object.DestroyImmediate(agentGO);
        }

        static void CreateWalkToTargetScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ground
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.transform.position = Vector3.zero;

            // light
            var light = new GameObject("Directional Light");
            var lightComp = light.AddComponent<Light>();
            lightComp.type = LightType.Directional;
            lightComp.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // agent
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ProcMo/Samples/Prefabs/Agent.prefab");
            if (prefab != null)
            {
                var agent = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                agent.transform.position = new Vector3(0f, 1f, -2f);

                // create target
                var target = GameObject.CreatePrimitive(PrimitiveType.Cube);
                target.name = "Target";
                target.transform.position = new Vector3(0f, 0.5f, 4f);

                // attach WalkToTargetDemo
                var demo = agent.AddComponent<ProcMo.Runtime.Demos.WalkToTargetDemo>();
                demo.target = target.transform;
            }

            // save scene
            if (!AssetDatabase.IsValidFolder("Assets/ProcMo/Samples/Scenes"))
                AssetDatabase.CreateFolder("Assets/ProcMo/Samples", "Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/ProcMo/Samples/Scenes/WalkToTarget.unity");
        }

        static void CreateMusicDanceScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ground
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.transform.position = Vector3.zero;

            // agent
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ProcMo/Samples/Prefabs/Agent.prefab");
            if (prefab != null)
            {
                var agent = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                agent.transform.position = new Vector3(0f, 1f, 0f);

                // attach MusicDanceDemo and leave clip unassigned for user to add
                agent.AddComponent<ProcMo.Runtime.Demos.MusicDanceDemo>();
            }

            // save scene
            if (!AssetDatabase.IsValidFolder("Assets/ProcMo/Samples/Scenes"))
                AssetDatabase.CreateFolder("Assets/ProcMo/Samples", "Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/ProcMo/Samples/Scenes/MusicDance.unity");
        }
    }
}
#endif