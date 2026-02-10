using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SnowballInteraction : MonoBehaviour
{
    private Snowball snowball;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    
    [Header("Snow Accumulation")]
    [SerializeField] private bool enableSnowAccumulation = true;
    [SerializeField] private float growthRate = 0.05f;
    [SerializeField] private float maxSize = 3.0f;
    [SerializeField] private float groundDetectionDistance = 0.1f;
    [SerializeField] private float minRollSpeed = 0.5f;
    [SerializeField] private float slowDownFactor = 0.98f;
    
    private bool isRolling = false;
    private Vector3 originalScale;
    private float currentGrowthFactor = 1.0f;

    private void Awake()
    {
        snowball = GetComponent<Snowball>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        
        originalScale = transform.localScale;

        grabInteractable.selectEntered.AddListener(OnPickUp);
        grabInteractable.selectExited.AddListener(OnDrop);
    }
    
    private void FixedUpdate()
    {
        if (!enableSnowAccumulation || !rb || grabInteractable.isSelected)
            return;
            
        CheckIfRolling();
        
        if (isRolling)
        {
            // Accumulate snow (grow in size)
            GrowSnowball();
            
            // Slow down the snowball
            SlowDownSnowball();
        }
    }

    private void CheckIfRolling()
    {
        // Check if snowball is on the ground
        bool isOnGround = Physics.Raycast(transform.position, Vector3.down, groundDetectionDistance);
        
        // Check if the snowball is moving fast enough to be considered "rolling"
        float horizontalSpeed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude;
        
        isRolling = isOnGround && horizontalSpeed > minRollSpeed;
    }
    
    private void GrowSnowball()
    {
        // Calculate the growth for this frame
        float growthThisFrame = growthRate * Time.fixedDeltaTime;
        
        // Apply the growth factor
        currentGrowthFactor = Mathf.Min(currentGrowthFactor + growthThisFrame, maxSize);
        
        // Apply the new scale
        transform.localScale = originalScale * currentGrowthFactor;
        
        // Adjust the mass of the rigidbody as the snowball grows
        if (rb != null)
        {
            // Mass increases with the cube of the scale (volume)
            rb.mass = rb.mass * (1 + growthThisFrame);
        }
    }
    
    private void SlowDownSnowball()
    {
        // Apply a damping factor to slow down the snowball
        rb.linearVelocity *= slowDownFactor;
    }

    private void OnPickUp(SelectEnterEventArgs args)
    {
        snowball.PickUp();
        isRolling = false;
    }

    private void OnDrop(SelectExitEventArgs args)
    {
        snowball.Drop();
        // Reset growth when dropped
        ResetGrowth();
    }
    
    private void ResetGrowth()
    {
        currentGrowthFactor = 1.0f;
        transform.localScale = originalScale;
        if (rb != null)
        {
            rb.mass = 1.0f; // Reset mass to default
        }
    }
}