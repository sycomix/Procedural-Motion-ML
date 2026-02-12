using UnityEngine;
using UnityEngine.AI;

namespace ProcMo.Runtime.Navigation
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavAgentAdapter : MonoBehaviour
    {
        private NavMeshAgent agent;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        public void MoveTo(Vector3 destination)
        {
            if (agent == null) return;
            agent.SetDestination(destination);
        }

        public bool HasPath => agent != null && !agent.pathPending && agent.hasPath;
    }
}