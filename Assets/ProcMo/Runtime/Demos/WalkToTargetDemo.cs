using UnityEngine;

namespace ProcMo.Runtime.Demos
{
    [RequireComponent(typeof(ProcMo.Runtime.Locomotion.LocomotionController))]
    public class WalkToTargetDemo : MonoBehaviour
    {
        public Transform target;
        private ProcMo.Runtime.Locomotion.LocomotionController locomotion;

        void Awake()
        {
            locomotion = GetComponent<ProcMo.Runtime.Locomotion.LocomotionController>();
        }

        void Start()
        {
            if (target != null)
            {
                locomotion.SetTarget(target.position);
                locomotion.SetMode(ProcMo.Runtime.BehaviorMode.Walk);
            }
        }

        void Update()
        {
            // keep target updated in case it moves
            if (target != null)
                locomotion.SetTarget(target.position);
        }
    }
}
