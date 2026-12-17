
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CustomerOrder : MonoBehaviour
{
    public CheckoutScanner checkoutScanner;
    public DialogueManager dialogueManager;
    public Transform exitPoint;

    public string requestedProduct = "Milk";

    // Kiek sekundziu rodoma galutine kaina
    public float checkoutDelay = 3f;

    private NavMeshAgent agent;
    private CustomerMovement movement;

    private bool waitingAtCheckout = false;
    private bool orderCompleted = false;
    private bool leavingStore = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        movement = GetComponent<CustomerMovement>();

        // Klausomes, kada kasa nuskenuoja preke
        if (checkoutScanner != null)
        {
            checkoutScanner.OnProductScanned += CheckProduct;
        }
    }

    void Update()
    {
        // Klientas ateina prie kasos
        if (!waitingAtCheckout && !orderCompleted)
        {
            if (movement != null && !movement.enabled)
            {
                waitingAtCheckout = true;

                string message =
                    "Customer: Hey, can I get some " +
                    requestedProduct.ToLower() + "?";

                Debug.Log(message);

                if (dialogueManager != null)
                {
                    dialogueManager.ShowDialogue(message);
                }
            }
        }

        // Patikriname, ar klientas pasieke isejima
        if (leavingStore &&
            agent != null &&
            agent.isOnNavMesh &&
            !agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            Debug.Log("Customer left the store!");

            if (dialogueManager != null)
            {
                dialogueManager.HideDialogue();
            }

            Destroy(gameObject);
        }
    }

    // Tikriname nuskenuota preke
    void CheckProduct(Product product)
    {
        if (!waitingAtCheckout || orderCompleted)
            return;

        if (product.productName != requestedProduct)
        {
            Debug.Log("Wrong product!");
            return;
        }

        // Uzsakymas ivykdytas
        orderCompleted = true;

        Debug.Log("Order completed!");

        if (dialogueManager != null)
        {
            dialogueManager.ShowDialogue(
                "Customer: Thanks! Have a good night."
            );
        }

        // Pradedame 3 sekundziu laukima
        StartCoroutine(FinishOrder());
    }

    private IEnumerator FinishOrder()
    {
        // Laukiame, kad zaidejas pamatytu kaina
        yield return new WaitForSeconds(checkoutDelay);

        // Nunuliname kasa
        if (checkoutScanner != null)
        {
            checkoutScanner.ResetCheckout();
        }

        // Siunciame klienta prie isejimo
        if (exitPoint != null &&
            agent != null &&
            agent.isOnNavMesh)
        {
            if (agent.SetDestination(exitPoint.position))
            {
                leavingStore = true;
            }
        }
        else
        {
            Debug.LogWarning(
                "Customer cannot leave: ExitPoint or NavMesh missing!"
            );
        }
    }

    void OnDestroy()
    {
        // Atsijungiame nuo kasos ivykio
        if (checkoutScanner != null)
        {
            checkoutScanner.OnProductScanned -= CheckProduct;
        }
    }
}
