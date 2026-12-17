
using UnityEngine;
using System.Collections;

public class FlickeringLight : MonoBehaviour
{
    public Light storeLight;

    public float flickerDuration = 3f;
    public float flickerInterval = 0.1f;

    private float originalIntensity;
    private bool isFlickering = false;

    void Start()
    {
        if (storeLight != null)
            originalIntensity = storeLight.intensity;
    }

    public void StartFlickering()
    {
        if (!isFlickering && storeLight != null)
            StartCoroutine(Flicker());
    }

    private IEnumerator Flicker()
    {
        isFlickering = true;

        float timer = 0f;

        while (timer < flickerDuration)
        {
            storeLight.intensity =
                Random.Range(0f, originalIntensity);

            yield return new WaitForSeconds(flickerInterval);

            timer += flickerInterval;
        }

        storeLight.intensity = originalIntensity;
        isFlickering = false;
    }
}
