using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;


public class movability : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    public ObjectPlacement obj;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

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

        // Prevent it from jumping to hand by forcing it to stay fixed
        rb.constraints = RigidbodyConstraints.FreezeAll;

        // Prevent the grab from moving the object to the hand
        grabInteractable.trackPosition = false;
        grabInteractable.trackRotation = false;
    }

    private void OnGrab(UnityEngine.XR.Interaction.Toolkit.SelectEnterEventArgs args)
    {
        // Keep it locked in place and do not move it
        rb.constraints = RigidbodyConstraints.FreezeAll;
        obj.refill();
        // Ensure it stays fixed no matter what
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }

    private void OnRelease(UnityEngine.XR.Interaction.Toolkit.SelectExitEventArgs args)
    {
        // Keep it fixed in place even after release
        rb.constraints = RigidbodyConstraints.FreezeAll;

        // Reset its position/rotation (optional)
        transform.position = originalPosition;
        transform.rotation = originalRotation;
    }
}





