
using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class CheckoutScanner : MonoBehaviour
{
    // Kasos monitoriaus tekstai
    public TextMeshProUGUI totalText;
    public TextMeshProUGUI itemsText;

    // Ivykis, pran esantis apie nuskenuota preke
    public event Action<Product> OnProductScanned;

    // Dabartine pirkimo suma
    private float total = 0f;

    // Dabartinio kliento nuskenuotos prekes
    private HashSet<Product> scannedProducts =
        new HashSet<Product>();

    // Jau parduotos prekes
    private HashSet<Product> completedProducts =
        new HashSet<Product>();

    // Prekiu sarasas kasos monitoriui
    private List<Product> products =
        new List<Product>();

    void Start()
    {
        UpdateDisplay();
    }

    private void OnTriggerEnter(Collider other)
    {
        Product product = other.GetComponent<Product>();

        // Tikriname, ar objektas yra preke
        if (product == null)
            return;

        // Neleidziame nuskenuoti tos pacios prekes
        if (scannedProducts.Contains(product) ||
            completedProducts.Contains(product))
        {
            return;
        }

        // Issaugome nuskenuota preke
        scannedProducts.Add(product);
        products.Add(product);

        // Apskaiciuojame bendra suma
        total += product.price;

        // Atnaujiname monitoriu
        UpdateDisplay();

        Debug.Log(
            "Scanned: " + product.productName +
            " | Price: " + product.price.ToString("F2") +
            " | Total: " + total.ToString("F2")
        );

        // Pranesame klientui apie nuskenuota preke
        OnProductScanned?.Invoke(product);
    }

    private void UpdateDisplay()
    {
        if (itemsText != null)
        {
            string itemList = "ITEMS:\n";

            foreach (Product product in products)
            {
                if (product != null)
                {
                    itemList += product.productName +
                                "  €" + product.price.ToString("F2") +
                                "\n";
                }
            }

            itemsText.text = itemList;
        }

        if (totalText != null)
        {
            totalText.text =
                "TOTAL: €" + total.ToString("F2");
        }
    }

    // Isvalome kasa po kliento aptarnavimo
    public void ResetCheckout()
    {
        // Perkeliame prekes i parduotu sarasa
        completedProducts.UnionWith(scannedProducts);

        // Nunuliname suma
        total = 0f;

        // Isvalome dabartinio kliento prekes
        scannedProducts.Clear();
        products.Clear();

        // Atnaujiname ekrana
        UpdateDisplay();

        Debug.Log("Checkout reset!");
    }
}
