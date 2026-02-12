using UnityEngine;

namespace ProcMo.Runtime
{
    public interface ICharacterController
    {
        void SetTarget(Vector3 position);
        void SetMode(BehaviorMode mode);
    }
}