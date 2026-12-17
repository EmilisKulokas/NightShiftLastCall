
using UnityEngine;
using System.Collections;

public class CustomerSpawner : MonoBehaviour
{
    public CustomerOrder customerPrefab;

    public Transform spawnPoint;
    public Transform checkoutPoint;
    public Transform exitPoint;

    public CheckoutScanner checkoutScanner;
    public DialogueManager dialogueManager;

    public int customerCount = 3;
    public float timeBetweenCustomers = 3f;

    private string[] possibleProducts =
    {
        "Milk",
        "Bread"
    };

    private IEnumerator Start()
    {
        for (int i = 0; i < customerCount; i++)
        {
            SpawnCustomer();

            // Laukiame kol dabartinis klientas iseis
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

    private CustomerOrder currentCustomer;

    void SpawnCustomer()
    {
        if (customerPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Missing customer prefab or spawn point!");
            return;
        }

        currentCustomer = Instantiate(
            customerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        // Atsitiktinis uzsakymas
        int index = Random.Range(0, possibleProducts.Length);

        currentCustomer.requestedProduct =
            possibleProducts[index];

        // Priskiriame reikiamus objektus
        currentCustomer.checkoutScanner = checkoutScanner;
        currentCustomer.dialogueManager = dialogueManager;
        currentCustomer.exitPoint = exitPoint;

        CustomerMovement movement =
            currentCustomer.GetComponent<CustomerMovement>();

        if (movement != null)
            movement.checkoutPoint = checkoutPoint;

        Debug.Log(
            "New customer spawned! Order: " +
            currentCustomer.requestedProduct
        );
    }
}
