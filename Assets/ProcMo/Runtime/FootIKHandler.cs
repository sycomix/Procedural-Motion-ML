using UnityEngine;

namespace ProcMo.Runtime.IK
{
    [RequireComponent(typeof(Animator))]
    public class FootIKHandler : MonoBehaviour
    {
        public enum Leg { Left = 0, Right = 1 }

        [Tooltip("Optional reference to GaitGenerator for procedural foot targets")]
        public ProcMo.Runtime.Gait.GaitGenerator gait;
        [Tooltip("Root transform used for local foot target generation (defaults to this.transform)")]
        public Transform rootTransform;

        [Header("Grounding")]
        public LayerMask groundLayers = ~0;
        public float raycastDistance = 1.5f;
        public float footHeightOffset = 0.02f;

        [Header("Smoothing")]
        public float positionSmoothing = 8f;
        public float weightSmoothing = 8f;

        // runtime state
        Vector3 leftPosSmoothed;
        Vector3 rightPosSmoothed;
        float leftWeightSmoothed;
        float rightWeightSmoothed;

        void Awake()
        {
            if (rootTransform == null) rootTransform = transform;
        }

        /// <summary>
        /// Samples the ground under a world-space position. Returns the adjusted foot position on ground.
        /// </summary>
        public Vector3 SampleGroundPoint(Vector3 worldPos)
        {
            Ray ray = new Ray(worldPos + Vector3.up * 0.5f, Vector3.down);
            if (Physics.Raycast(ray, out RaycastHit hit, raycastDistance + 0.5f, groundLayers.value))
            {
                return hit.point + Vector3.up * footHeightOffset;
            }
            return worldPos;
        }

        /// <summary>
        /// Returns the intended foot target in world space for the specified leg using GaitGenerator if available.
        /// </summary>
        public Vector3 GetIntendedFootWorld(Leg leg)
        {
            if (gait != null && rootTransform != null)
            {
                return gait.GetFootTargetWorld((ProcMo.Runtime.Gait.GaitGenerator.Leg)leg, rootTransform);
            }

            // Fallback: use current bone position
            var anim = GetComponent<Animator>();
            if (anim != null)
            {
                Transform bone = leg == Leg.Left ? anim.GetBoneTransform(HumanBodyBones.LeftFoot) : anim.GetBoneTransform(HumanBodyBones.RightFoot);
                if (bone != null) return bone.position;
            }
            return rootTransform.position;
        }

        private void OnAnimatorIK(int layerIndex)
        {
            var anim = GetComponent<Animator>();
            if (anim == null) return;

            // Compute targets
            Vector3 leftTarget = SampleGroundPoint(GetIntendedFootWorld(Leg.Left));
            Vector3 rightTarget = SampleGroundPoint(GetIntendedFootWorld(Leg.Right));

            // Determine weights: if leg is swinging, reduce IK weight so foot can lift
            float leftWeight = 1f;
            float rightWeight = 1f;
            if (gait != null)
            {
                float leftSwing = gait.GetLegSwingProgress(ProcMo.Runtime.Gait.GaitGenerator.Leg.Left);
                float rightSwing = gait.GetLegSwingProgress(ProcMo.Runtime.Gait.GaitGenerator.Leg.Right);
                // weight inversely proportional to swing progress (swing reduces weight)
                leftWeight = 1f - Mathf.Clamp01(leftSwing);
                rightWeight = 1f - Mathf.Clamp01(rightSwing);
            }

            // Smooth positions & weights
            leftPosSmoothed = Vector3.Lerp(leftPosSmoothed, leftTarget, 1f - Mathf.Exp(-positionSmoothing * Time.deltaTime));
            rightPosSmoothed = Vector3.Lerp(rightPosSmoothed, rightTarget, 1f - Mathf.Exp(-positionSmoothing * Time.deltaTime));
            leftWeightSmoothed = Mathf.Lerp(leftWeightSmoothed, leftWeight, 1f - Mathf.Exp(-weightSmoothing * Time.deltaTime));
            rightWeightSmoothed = Mathf.Lerp(rightWeightSmoothed, rightWeight, 1f - Mathf.Exp(-weightSmoothing * Time.deltaTime));

            // Apply to animator IK
            anim.SetIKPositionWeight(AvatarIKGoal.LeftFoot, leftWeightSmoothed);
            anim.SetIKPosition(AvatarIKGoal.LeftFoot, leftPosSmoothed);
            anim.SetIKRotationWeight(AvatarIKGoal.LeftFoot, leftWeightSmoothed);

            anim.SetIKPositionWeight(AvatarIKGoal.RightFoot, rightWeightSmoothed);
            anim.SetIKPosition(AvatarIKGoal.RightFoot, rightPosSmoothed);
            anim.SetIKRotationWeight(AvatarIKGoal.RightFoot, rightWeightSmoothed);

            // Set a rotation aligned with ground normal if available (best effort)
            // For simplicity, align foot up with world up in absence of more data
            Quaternion leftRot = Quaternion.LookRotation(rootTransform.forward, Vector3.up);
            Quaternion rightRot = Quaternion.LookRotation(rootTransform.forward, Vector3.up);
            anim.SetIKRotation(AvatarIKGoal.LeftFoot, leftRot);
            anim.SetIKRotation(AvatarIKGoal.RightFoot, rightRot);
        }
    }
}
    }
}