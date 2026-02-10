using UnityEngine;

public class CameraLock : MonoBehaviour
{
    public Vector3 lockedPosition = new Vector3(0, 5, -10);  // The locked position you want
    public Quaternion lockedRotation = Quaternion.Euler(30, 0, 0);  // The locked rotation

    private Camera mainCamera;

    private void Start()
    {
        // Get the main camera
        mainCamera = Camera.main;

        // Set the camera position and rotation to the locked position and rotation
        if (mainCamera != null)
        {
            mainCamera.transform.position = lockedPosition;
            mainCamera.transform.rotation = lockedRotation;
        }
    }

    private void Update()
    {
        // Keep the camera at the locked position and rotation (if needed continuously)
        if (mainCamera != null)
        {
            mainCamera.transform.position = lockedPosition;
            mainCamera.transform.rotation = lockedRotation;
        }
    }
}

