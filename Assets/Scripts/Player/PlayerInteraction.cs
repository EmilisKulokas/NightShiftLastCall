
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;

    private GameObject heldObject;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (heldObject == null)
                TryPickUp();
            else
                DropObject();
        }

        if (heldObject != null)
        {
            heldObject.transform.position =
                playerCamera.transform.position +
                playerCamera.transform.forward * 1.5f;
        }
    }

    void TryPickUp()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            if (hit.collider.CompareTag("Pickup"))
            {
                heldObject = hit.collider.gameObject;
                heldObject.transform.SetParent(null);

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();

                if (rb != null)
                    rb.isKinematic = true;

                Collider col = heldObject.GetComponent<Collider>();

                if (col != null)
                    col.enabled = false;
            }
        }
    }

    void DropObject()
    {
        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        Collider col = heldObject.GetComponent<Collider>();

        if (col != null)
            col.enabled = true;

        if (rb != null)
            rb.isKinematic = false;

        heldObject = null;
    }
}
