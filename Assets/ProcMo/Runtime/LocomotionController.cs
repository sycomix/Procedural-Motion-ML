using UnityEngine;

namespace ProcMo.Runtime.Locomotion
{
    public interface ICharacterController
    {
        void SetTarget(Vector3 position);
        void SetMode(BehaviorMode mode);
    }

    [RequireComponent(typeof(Animator))]
    public class LocomotionController : MonoBehaviour, ICharacterController
    {
        public float maxSpeed = 1.5f;
        public float rotationSpeed = 8f;

        public ProcMo.Runtime.Gait.GaitGenerator gait;
        private Vector3 target;
        private BehaviorMode mode = BehaviorMode.Idle;
        private Animator animator;

        void Awake()
        {
            animator = GetComponent<Animator>();
        }

        private void Update()
        {
            // advance gait phase
            gait?.Tick(Time.deltaTime);

            if (mode == BehaviorMode.Walk || mode == BehaviorMode.Navigate)
            {
                var dir = (target - transform.position);
                dir.y = 0;
                float dist = dir.magnitude;
                if (dist > 0.05f)
                {
                    Vector3 moveDir = dir.normalized;
                    // rotate smoothly toward movement direction
                    if (moveDir != Vector3.zero)
                    {
                        var targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                    }

                    // basic kinematic movement (root translation)
                    float moveAmount = Mathf.Min(maxSpeed * Time.deltaTime, dist);
                    transform.position += transform.forward * moveAmount;

                    // expose speed to animator if present
                    if (animator != null)
                        animator.SetFloat("Speed", moveAmount / Time.deltaTime);
                }
                else
                {
                    if (animator != null)
                        animator.SetFloat("Speed", 0f);
                }
            }
        }

        public void SetTarget(Vector3 position)
        {
            target = position;
        }

        public void SetMode(BehaviorMode m)
        {
            mode = m;
        }
    }
}