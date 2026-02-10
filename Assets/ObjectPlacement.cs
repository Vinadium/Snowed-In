using UnityEngine;
using UnityEngine.XR;

public class ObjectPlacement : MonoBehaviour
{
    public XRNode inputSource; // For right controller input
    public GameObject[] objectsToPlace; // Array of objects to place
    public float placementDistance = 3f; // Max distance the object can be placed at
    public BuildModeToggle trigger; // Reference to the BuildModeToggle script
    public Transform rightController; // The position of the right controller
    private GameObject currentObject;

    private float MaxSnow = 100f;
    private float CurrSnow;

    private int currentObjectIndex = 0; // Index for the currently selected object
    private InputDevice rightControllerDevice;

    private void Start()
    {
        CurrSnow = MaxSnow;
        // Initialize the right controller device
        rightControllerDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        Debug.Log("Right Controller Device Initialized");
    }

    private void Update()
    {
        if (objectsToPlace == null || objectsToPlace.Length == 0 || !InBuildMode()) return;

        // Make sure rightControllerDevice is correctly initialized
        while (!rightControllerDevice.isValid)
        {
            Debug.LogWarning("Right Controller Device not valid. Reinitializing...");
            rightControllerDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            return;
        }

        // Check if the trigger on the right controller is pressed
        bool triggerPressed = false;

        // Try to get the trigger value (using both the trigger button and trigger axis as fallback)
        rightControllerDevice.TryGetFeatureValue(CommonUsages.triggerButton, out triggerPressed);

        // If trigger is pressed, start or update object placement
        if (triggerPressed && CurrSnow >= 20)
        {
            HandleObjectPreviewPlacement();
        }

        // When the trigger is released, place the object if there's enough snow
        if (!triggerPressed && currentObject != null && CurrSnow >= 20)
        {
            CurrSnow -= 20f;
            if (trigger != null) 
            {
                trigger.UpdateSnowBar(MaxSnow, CurrSnow); // Update snow bar if the trigger exists
            }
            PlaceObject();
        }

        // Handle object cycling (e.g., using the joystick or a button press)
        HandleObjectSelection();
    }

    private void HandleObjectPreviewPlacement()
    {
        // Raycast from the right controller to determine where to place the object
        RaycastHit hit;
        Ray ray = new Ray(rightController.position, rightController.forward);

        if (Physics.Raycast(ray, out hit, placementDistance))
        {
            Vector3 placementPosition = hit.point;

            // If the object isn't already instantiated, create it as a preview
            if (currentObject == null)
            {
                currentObject = Instantiate(objectsToPlace[currentObjectIndex], placementPosition, Quaternion.identity);
            }
            else
            {
                // Update the position of the object as the player moves the controller
                currentObject.transform.position = placementPosition;
            }
        }
    }

    private void PlaceObject()
    {
        // Place the object and finalize its position
        if (currentObject != null)
        {
            Debug.Log("Object Placed at " + currentObject.transform.position);
            currentObject = null;
        }
    }

    private bool InBuildMode()
    {
        // Check if the player is in build mode (toggle by the other script)
        return trigger != null && trigger.GetBuildMode(); // Ensure the trigger is not null
    }

    private void HandleObjectSelection()
    {
        // Detect controller input to change the selected object
        if (rightControllerDevice.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonPressed) && buttonPressed)
        {
            // Example: Use the "Primary Button" (usually A on Oculus controllers) to cycle forward
            SelectNextObject();
        }
        else if (rightControllerDevice.TryGetFeatureValue(CommonUsages.secondaryButton, out bool secondaryButtonPressed) && secondaryButtonPressed)
        {
            // Use the "Secondary Button" (usually B on Oculus controllers) to cycle backward
            SelectPreviousObject();
        }
    }

    private void SelectNextObject()
    {
        // Cycle forward through the objects list
        currentObjectIndex = (currentObjectIndex + 1) % objectsToPlace.Length;
        Debug.Log("Selected Object: " + objectsToPlace[currentObjectIndex].name);
    }

    private void SelectPreviousObject()
    {
        // Cycle backward through the objects list
        currentObjectIndex = (currentObjectIndex - 1 + objectsToPlace.Length) % objectsToPlace.Length;
        Debug.Log("Selected Object: " + objectsToPlace[currentObjectIndex].name);
    }

    public void refill()
    {
        CurrSnow = MaxSnow;
    }
}