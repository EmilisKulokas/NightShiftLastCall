
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CustomerMovement : MonoBehaviour
{
    public Transform checkoutPoint;
    public Transform shoppingPoint;

    public float minShoppingTime = 2f;
    public float maxShoppingTime = 4f;

    private NavMeshAgent agent;
    private Animator animator;

    private IEnumerator Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (agent == null || !agent.isOnNavMesh)
        {
            Debug.LogError("Customer has no valid NavMeshAgent!");
            yield break;
        }

        // 1. Einame prie lentynos
        if (shoppingPoint != null)
        {
            yield return MoveTo(shoppingPoint.position);

            // Sustabdome NPC
            agent.isStopped = true;
            agent.velocity = Vector3.zero;

            // Palaukiame, kad isijungtu Idle
            yield return new WaitForSeconds(0.2f);

            // 2. Atliekame Pick animacija
            if (animator != null)
            {
                animator.SetTrigger("DoPick");
                Debug.Log("Customer is picking a product!");
            }

            // 3. Klientas dar apziuri lentyna
            float waitTime = Random.Range(
                minShoppingTime,
                maxShoppingTime
            );

            yield return new WaitForSeconds(waitTime);

            agent.isStopped = false;
        }

        // 4. Einame prie kasos
        if (checkoutPoint != null)
        {
            yield return MoveTo(checkoutPoint.position);
        }
        else
        {
            Debug.LogWarning("CheckoutPoint is missing!");
            yield break;
        }

        Debug.Log("Customer arrived at checkout!");

        // CustomerOrder atpazista atvykima
        enabled = false;
    }

    private IEnumerator MoveTo(Vector3 destination)
    {
        if (!agent.SetDestination(destination))
        {
            Debug.LogWarning("Could not set destination!");
            yield break;
        }

        float elapsed = 0f;
        const float maxTravelTime = 30f;

        while (elapsed < maxTravelTime)
        {
            if (!agent.pathPending)
            {
                if (agent.pathStatus ==
                    NavMeshPathStatus.PathInvalid)
                {
                    Debug.LogWarning("Invalid customer path!");
                    yield break;
                }

                if (agent.remainingDistance <=
                    agent.stoppingDistance)
                {
                    yield break;
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        Debug.LogWarning("Customer movement timed out!");
    }
}
