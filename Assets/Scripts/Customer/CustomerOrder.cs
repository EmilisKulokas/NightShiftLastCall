
using UnityEngine;
using UnityEngine.AI;

public class CustomerOrder : MonoBehaviour
{
    public CheckoutScanner checkoutScanner;
    public Transform exitPoint;
    public DialogueManager dialogueManager;

    public string requestedProduct = "Milk";

    private NavMeshAgent agent;
    private bool orderCompleted = false;
    private bool waitingAtCheckout = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (checkoutScanner != null)
            checkoutScanner.OnProductScanned += CheckProduct;
    }

    void Update()
    {
        if (!waitingAtCheckout && !orderCompleted)
        {
            // Laukiame, kol CustomerMovement baigs judėjimą
            CustomerMovement movement =
                GetComponent<CustomerMovement>();

            if (movement != null && !movement.enabled)
            {
                waitingAtCheckout = true;

                Debug.Log("Customer: I want " + requestedProduct);
                if (dialogueManager != null)
                {
                    dialogueManager.ShowDialogue(
                        "Customer: Hey, can I get some " +
                        requestedProduct.ToLower() + "?"
                    );
                }
            }
        }

        if (orderCompleted && !agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            Debug.Log("Customer left the store!");
            if (dialogueManager != null)
                dialogueManager.HideDialogue();
            Destroy(gameObject);
        }
    }

    void CheckProduct(Product product)
    {
        if (!waitingAtCheckout || orderCompleted)
            return;

        if (product.productName == requestedProduct)
        {
            Debug.Log("Correct product! Order completed.");

            if (dialogueManager != null)
            {
                dialogueManager.ShowDialogue(
                    "Customer: Thanks! Have a good night."
                );
            }

            orderCompleted = true;

            if (exitPoint != null)
                agent.SetDestination(exitPoint.position);
        }
    }

    void OnDestroy()
    {
        if (checkoutScanner != null)
            checkoutScanner.OnProductScanned -= CheckProduct;
    }
}
