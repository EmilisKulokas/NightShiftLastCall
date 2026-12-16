
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CheckoutScanner : MonoBehaviour
{
    public TextMeshProUGUI totalText;

    private float total = 0f;

    // Saugo jau nuskenuotus objektus
    private HashSet<Product> scannedProducts = new HashSet<Product>();

    void Start()
    {
        UpdateDisplay();
    }

    private void OnTriggerEnter(Collider other)
    {
        Product product = other.GetComponent<Product>();

        // Jeigu tai ne prekė arba jau nuskenuota – nieko nedarome
        if (product == null || scannedProducts.Contains(product))
            return;

        // Pažymime, kad prekė jau nuskenuota
        scannedProducts.Add(product);

        // Pridedame prekės kainą
        total += product.price;

        Debug.Log("Scanned: " + product.productName);

        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (totalText != null)
        {
            totalText.text = "TOTAL: €" + total.ToString("F2");
        }
    }

    // Vėliau naudosime naujam pirkimui
    public void ResetCheckout()
    {
        total = 0f;
        scannedProducts.Clear();
        UpdateDisplay();
    }
}
