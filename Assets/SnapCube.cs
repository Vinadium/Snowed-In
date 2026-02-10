using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;


public class CubeSnapXR : MonoBehaviour
{
    public float snapDistance = 100f; // Adjust based on cube size
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        // Subscribe to grab events
        
    }

    private void OnGrab(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor)
    {
        // Logic when the cube is grabbed, if needed.
        Debug.Log("Grabbed!");
    }

    private void OnRelease(UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor interactor)
    {
        // Snap the cube when it's released
        Debug.Log("Release!");
        SnapToNearestCube();
    }

    void SnapToNearestCube()
    {
        // Find the nearest cube to snap to
        Collider[] nearbyCubes = Physics.OverlapSphere(transform.position, snapDistance);

        Collider nearestCube = null;
        float nearestDistance = Mathf.Infinity;
        Vector3 closestFacePosition = Vector3.zero;

        foreach (Collider cube in nearbyCubes)
        {
            if (cube.CompareTag("SnowCube") && cube != GetComponent<Collider>())
            {
                // Get the distance to the center of the other cube
                float distance = Vector3.Distance(transform.position, cube.transform.position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestCube = cube;
                }
            }
        }

        if (nearestCube != null)
        {
            // Now we need to calculate the closest face on the nearest cube
            closestFacePosition = GetClosestFacePosition(nearestCube.transform);

            // Snap the cube to the nearest face
            transform.position = closestFacePosition;
        }
    }

    Vector3 GetClosestFacePosition(Transform targetCubeTransform)
    {
        // Cube's dimensions (assuming it's a 1x1x1 cube)
        Vector3 cubeSize = targetCubeTransform.GetComponent<Collider>().bounds.size;

        // Possible face positions (center of each face of the cube)
        Vector3[] possibleFacePositions = new Vector3[6];

        // Calculate the 6 face positions
        possibleFacePositions[0] = targetCubeTransform.position + new Vector3(cubeSize.x / 2, 0, 0); // Right
        possibleFacePositions[1] = targetCubeTransform.position + new Vector3(-cubeSize.x / 2, 0, 0); // Left
        possibleFacePositions[2] = targetCubeTransform.position + new Vector3(0, cubeSize.y / 2, 0); // Top
        possibleFacePositions[3] = targetCubeTransform.position + new Vector3(0, -cubeSize.y / 2, 0); // Bottom
        possibleFacePositions[4] = targetCubeTransform.position + new Vector3(0, 0, cubeSize.z / 2); // Front
        possibleFacePositions[5] = targetCubeTransform.position + new Vector3(0, 0, -cubeSize.z / 2); // Back

        // Find the closest face position
        Vector3 closestFace = possibleFacePositions[0];
        float minDistance = Mathf.Infinity;

        foreach (var facePosition in possibleFacePositions)
        {
            float distance = Vector3.Distance(transform.position, facePosition);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestFace = facePosition;
            }
        }

        return closestFace;
    }
}