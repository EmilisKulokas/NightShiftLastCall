
using UnityEngine;
using UnityEngine.AI;

public class CustomerAnimation : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (agent == null || animator == null)
            return;

        bool isWalking =
            agent.enabled &&
            agent.isOnNavMesh &&
            agent.velocity.sqrMagnitude > 0.01f;

        animator.SetBool("IsWalking", isWalking);
    }
}
