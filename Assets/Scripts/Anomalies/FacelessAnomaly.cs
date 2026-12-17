
using UnityEngine;
using System.Collections;

public class FacelessAnomaly : MonoBehaviour
{
    public Camera playerCamera;
    public Transform head;
    public FlickeringLight flickeringLight;

    public AudioSource anomalyAudio;
    public AudioClip horrorSound;

    public float maxLookTime = 3f;
    public float detectionDistance = 5f;
    public float turnSpeed = 360f;

    private float lookTimer = 0f;
    private bool anomalyTriggered = false;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (anomalyAudio == null)
            anomalyAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (anomalyTriggered ||
            playerCamera == null ||
            head == null)
            return;

        Vector3 direction =
            head.position - playerCamera.transform.position;

        float distance = direction.magnitude;

        if (distance > detectionDistance)
        {
            lookTimer = 0f;
            return;
        }

        float angle = Vector3.Angle(
            playerCamera.transform.forward,
            direction
        );

        bool lookingAtHead = angle < 12f;

        if (lookingAtHead)
        {
            if (Physics.Raycast(
                playerCamera.transform.position,
                direction.normalized,
                out RaycastHit hit,
                distance + 0.5f))
            {
                lookingAtHead =
                    hit.transform == head ||
                    hit.transform.IsChildOf(head);
            }
            else
            {
                lookingAtHead = false;
            }
        }

        if (lookingAtHead)
        {
            lookTimer += Time.deltaTime;

            if (lookTimer >= maxLookTime)
                TriggerAnomaly();
        }
        else
        {
            lookTimer = 0f;
        }
    }

    void TriggerAnomaly()
    {
        anomalyTriggered = true;

        Debug.Log("FACELESS ANOMALY TRIGGERED!");

        if (flickeringLight != null)
            flickeringLight.StartFlickering();

        if (anomalyAudio != null && horrorSound != null)
            anomalyAudio.PlayOneShot(horrorSound);

        StartCoroutine(TurnTowardsPlayer());
    }

    private IEnumerator TurnTowardsPlayer()
    {
        while (playerCamera != null)
        {
            Vector3 direction =
                playerCamera.transform.position - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                yield break;

            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );

            if (Quaternion.Angle(
                transform.rotation, targetRotation) < 1f)
                break;

            yield return null;
        }
    }
}
