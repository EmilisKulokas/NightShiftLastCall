
using UnityEngine;
using System.Collections;

public class CustomerSpawner : MonoBehaviour
{
    public CustomerOrder customerPrefab;

    public Transform spawnPoint;
    public Transform checkoutPoint;
    public Transform exitPoint;

    public Transform[] shoppingPoints;

    public CheckoutScanner checkoutScanner;
    public DialogueManager dialogueManager;

    public int customerCount = 3;
    public float timeBetweenCustomers = 3f;

    private CustomerOrder currentCustomer;

    private string[] possibleProducts =
    {
        "Milk",
        "Bread"
    };

    private IEnumerator Start()
    {
        if (customerPrefab == null || spawnPoint == null)
        {
            Debug.LogError("CustomerSpawner is missing references!");
            yield break;
        }

        for (int i = 0; i < customerCount; i++)
        {
            SpawnCustomer();

            yield return new WaitUntil(
                () => currentCustomer == null
            );

            if (i < customerCount - 1)
            {
                yield return new WaitForSeconds(
                    timeBetweenCustomers
                );
            }
        }

        Debug.Log("All customers served!");
    }

    private void SpawnCustomer()
    {
        currentCustomer = Instantiate(
            customerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        int index = Random.Range(0, possibleProducts.Length);

        currentCustomer.requestedProduct = possibleProducts[index];
        currentCustomer.checkoutScanner = checkoutScanner;
        currentCustomer.dialogueManager = dialogueManager;
        currentCustomer.exitPoint = exitPoint;

        CustomerMovement movement =
            currentCustomer.GetComponent<CustomerMovement>();

        if (movement != null)
        {
            movement.checkoutPoint = checkoutPoint;

            if (shoppingPoints != null && shoppingPoints.Length > 0)
            {
                int pointIndex = Random.Range(0, shoppingPoints.Length);

                movement.shoppingPoint = shoppingPoints[pointIndex];
            }
        }

        Debug.Log(
            "New customer spawned! Order: " +
            currentCustomer.requestedProduct
        );
    }
}
