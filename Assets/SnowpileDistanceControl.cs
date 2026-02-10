using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class SnowpileDistanceControl : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    [Header("Grab Distance Settings")]
    public float maxGrabDistance = 1.5f; // Maximum distance to allow grab
    private Transform playerHand; // The player's hand reference

    private void Start()
    {
        // Get the XRGrabInteractable and Rigidbody components
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();

        // Store the original position and rotation
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        // Subscribe to grab and release events
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);

        // Prevent the object from moving to the hand
        grabInteractable.trackPosition = false;
        grabInteractable.trackRotation = false;

        // Completely freeze the object in place
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    private void Update()
    {
        // Find the player's hand (first interactor that tries to grab it)
        if (grabInteractable.isSelected && playerHand == null)
        {
            playerHand = grabInteractable.interactorsSelecting[0].transform;
        }

        // Check distance between the object and the player hand
        if (playerHand != null)
        {
            float distance = Vector3.Distance(playerHand.position, transform.position);

            // If the player is too far, force release the object
            if (distance > maxGrabDistance)
            {
                grabInteractable.interactionManager.SelectExit(grabInteractable.interactorsSelecting[0], grabInteractable);
            }
        }
    }

    private void OnGrab(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        // Completely freeze the object when grabbed
        rb.constraints = RigidbodyConstraints.FreezeAll;

        // Ensure the object doesn't jump or move
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }

    private void OnRelease(UnityEngine.XR.Interaction.Toolkit.SelectExitEventArgs args)
    {
        // Keep the object locked in place after release
        rb.constraints = RigidbodyConstraints.FreezeAll;
        playerHand = null;

        // Reset its position in case it slightly moved
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }
}


