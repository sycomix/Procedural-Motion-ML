using UnityEngine;

namespace ProcMo.Runtime.Gait
{
    [CreateAssetMenu(menuName = "ProcMo/GaitProfile")]
    public class GaitProfile : ScriptableObject
    {
        public float stepLength = 0.5f;
        public float stepHeight = 0.1f;
        public float stepFrequency = 1f;
        public float hipWidth = 0.3f;
        public AnimationCurve swingCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    }

    [RequireComponent(typeof(Animator))]
    public class GaitGenerator : MonoBehaviour
    {
        public enum Leg
        {
            Left = 0,
            Right = 1
        }

        public GaitProfile profile;
        private float phase;

        public void Tick(float deltaTime)
        {
            if (profile == null) return;
            phase += deltaTime * profile.stepFrequency;
        }

        /// <summary>
        /// Continuous phase value (may exceed 1.0). Use <see cref="PhaseNormalized"/> for [0,1).
        /// </summary>
        public float Phase => phase;

        /// <summary>
        /// Phase normalized to [0,1).
        /// </summary>
        public float PhaseNormalized => phase - Mathf.Floor(phase);

        /// <summary>
        /// Returns true when the specified leg is in its swing phase.
        /// Left swings in normalized phase [0,0.5); Right in [0.5,1.0).
        /// </summary>
        public bool IsLegSwinging(Leg leg)
        {
            var p = PhaseNormalized;
            return leg == Leg.Left ? p < 0.5f : p >= 0.5f;
        }

        /// <summary>
        /// Returns swing progress in [0,1] for the leg. 0 means stance or start; 1 means end of swing.
        /// </summary>
        public float GetLegSwingProgress(Leg leg)
        {
            var p = PhaseNormalized;
            if (leg == Leg.Left)
            {
                if (p >= 0.5f) return 0f;
                return Mathf.Clamp01(p * 2f);
            }
            else
            {
                if (p < 0.5f) return 0f;
                return Mathf.Clamp01((p - 0.5f) * 2f);
            }
        }

        /// <summary>
        /// Computes a world-space target position for the foot of the given leg.
        /// Uses a simple back-to-front step interpolation and a vertical sinusoidal lift.
        /// </summary>
        public Vector3 GetFootTargetWorld(Leg leg, Transform root)
        {
            if (profile == null || root == null) return root != null ? root.position : Vector3.zero;

            var forward = root.forward;
            var right = root.right;

            var lateral = leg == Leg.Left ? -profile.hipWidth * 0.5f : profile.hipWidth * 0.5f;
            var backLocal = forward * (-profile.stepLength * 0.5f) + right * lateral;
            var frontLocal = forward * (profile.stepLength * 0.5f) + right * lateral;

            var swing = GetLegSwingProgress(leg);
            var eased = profile.swingCurve.Evaluate(swing);
            var localPos = Vector3.Lerp(backLocal, frontLocal, eased);
            var y = Mathf.Sin(Mathf.PI * swing) * profile.stepHeight;
            localPos += Vector3.up * y;

            return root.TransformPoint(localPos);
        }
    }
}