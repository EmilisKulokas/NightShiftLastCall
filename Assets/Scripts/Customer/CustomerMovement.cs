
using UnityEngine;
using UnityEngine.AI;

public class CustomerMovement : MonoBehaviour
{
    public Transform checkoutPoint;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (checkoutPoint != null)
        {
            agent.SetDestination(checkoutPoint.position);
        }
    }

    void Update()
    {
        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            Debug.Log("Customer arrived at checkout!");
            enabled = false;
        }
    }
}
