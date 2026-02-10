using UnityEngine;

public class AttachOnCollision : MonoBehaviour
{
    public AudioClip attachSound; // Assign this in the Inspector
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogWarning("No AudioSource found on AttachOnCollision object. Adding one now.");
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collided object has the tag "MergedSnowball"
        if (collision.gameObject.CompareTag("MergedSnowball"))
        {
            // Get the contact point of the collision
            ContactPoint contact = collision.contacts[0];

            // Calculate the attachment point on the edge of the cylinder
            Vector3 attachPosition = CalculateEdgeAttachmentPoint(contact.point);

            // Attach the collided object to this cylinder at the calculated position
            AttachObject(collision.gameObject, attachPosition);

            // Play attach sound
            if (attachSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(attachSound);
            }
        }
    }

    private Vector3 CalculateEdgeAttachmentPoint(Vector3 collisionPoint)
    {
        Vector3 cylinderPosition = transform.position;
        float cylinderRadius = GetComponent<CapsuleCollider>().radius * transform.localScale.x;

        Vector3 direction = collisionPoint - cylinderPosition;
        direction.y = 0;

        Vector3 edgePosition = cylinderPosition + direction.normalized * cylinderRadius;
        edgePosition.y = collisionPoint.y;

        return edgePosition;
    }

    private void AttachObject(GameObject objectToAttach, Vector3 attachPosition)
    {
        objectToAttach.transform.SetParent(transform);
        objectToAttach.transform.position = attachPosition;

        Rigidbody rb = objectToAttach.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }
    }
}