#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace ProcMo.Editor
{
    public class GaitTunerWindow : EditorWindow
    {
        [MenuItem("ProcMo/Tools/Gait Tuner")]
        public static void ShowWindow()
        {
            GetWindow<GaitTunerWindow>("Gait Tuner");
        }

        private void OnGUI()
        {
            GUILayout.Label("Gait Tuner", EditorStyles.boldLabel);
            GUILayout.Label("TODO: sliders to tweak GaitProfile and preview on a selected character.");
        }
    }
}
#endif