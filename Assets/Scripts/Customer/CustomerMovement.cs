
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

    private IEnumerator Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null || !agent.isOnNavMesh)
        {
            Debug.LogError("Customer has no valid NavMeshAgent!");
            yield break;
        }

        // 1. Pirmiausia einame prie lentynos
        if (shoppingPoint != null)
        {
            yield return MoveTo(shoppingPoint.position);

            // 2. Apsipirkimo imitacija
            float waitTime = Random.Range(
                minShoppingTime,
                maxShoppingTime
            );

            Debug.Log("Customer is shopping...");

            yield return new WaitForSeconds(waitTime);
        }

        // 3. Einame prie kasos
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

        // CustomerOrder atpazins, kad NPC jau prie kasos
        enabled = false;
    }

    private IEnumerator MoveTo(Vector3 destination)
    {
        if (!agent.SetDestination(destination))
        {
            Debug.LogWarning("Could not set customer destination!");
            yield break;
        }

        float elapsed = 0f;
        const float maxTravelTime = 30f;

        while (elapsed < maxTravelTime)
        {
            if (!agent.pathPending)
            {
                if (agent.pathStatus == NavMeshPathStatus.PathInvalid)
                {
                    Debug.LogWarning("Invalid customer path!");
                    yield break;
                }

                if (agent.remainingDistance <= agent.stoppingDistance)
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
