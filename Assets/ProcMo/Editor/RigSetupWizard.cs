#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace ProcMo.Editor
{
    public class RigSetupWizard : EditorWindow
    {
        [MenuItem("ProcMo/Setup/Rig Wizard")]
        public static void ShowWindow()
        {
            GetWindow<RigSetupWizard>("Rig Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Rig Setup Wizard", EditorStyles.boldLabel);
            GUILayout.Label("TODO: rig validation and mapping assistant.");

            if (GUILayout.Button("Run Validation"))
            {
                // TODO: validate selected GameObject has a Humanoid Avatar and report problems
            }
        }
    }
}
#endif