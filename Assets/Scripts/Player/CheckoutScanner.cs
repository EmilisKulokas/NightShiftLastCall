using System;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CheckoutScanner : MonoBehaviour
{
    public TextMeshProUGUI totalText;
    public TextMeshProUGUI itemsText;

    private float total = 0f;

    private HashSet<Product> scannedProducts =
        new HashSet<Product>();

    private List<Product> products =
        new List<Product>();

    public event Action<Product> OnProductScanned;

    void Start()
    {
        UpdateDisplay();
    }

    private void OnTriggerEnter(Collider other)
    {
        Product product = other.GetComponent<Product>();

        if (product == null || scannedProducts.Contains(product))
            return;

        scannedProducts.Add(product);
        products.Add(product);
        OnProductScanned?.Invoke(product);

        total += product.price;

        Debug.Log("Scanned: " + product.productName);

        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (itemsText != null)
        {
            string itemList = "ITEMS:\n";

            foreach (Product product in products)
            {
                itemList += product.productName +
                            "  €" + product.price.ToString("F2") +
                            "\n";
            }

            itemsText.text = itemList;
        }

        if (totalText != null)
        {
            totalText.text =
                "TOTAL: €" + total.ToString("F2");
        }
    }

    public void ResetCheckout()
    {
        total = 0f;
        scannedProducts.Clear();
        products.Clear();

        UpdateDisplay();
    }
}
