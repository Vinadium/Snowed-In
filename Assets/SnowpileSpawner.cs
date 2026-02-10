using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class SnowpileSpawner : MonoBehaviour
{
    public GameObject snowPilePrefab;
    public Transform spawnPoint;
    public InputActionReference spawnAction;
    public int maxSnowPiles = 3;
    public Vector3 customRotationEuler = new Vector3(0f, 0f, 0f); // Set desired rotation
    public Vector3 customScale = new Vector3(0.5f, 0.5f, 0.5f);    // Set desired scale
    public float fixedYPosition = 0f;                              // Z-coordinate lock

    private int snowPilesLeft;
    public int pilesLeft => snowPilesLeft;

    void Start()
    {
        snowPilesLeft = maxSnowPiles;

        if (spawnAction != null)
        {
            spawnAction.action.performed += ctx => TrySpawnSnowPile();
            spawnAction.action.Enable();
        }
    }

    void TrySpawnSnowPile()
    {
        if (snowPilesLeft > 0)
        {
            // Lock Z coordinate
            Vector3 spawnPosition = new Vector3(
                spawnPoint.position.x,
                fixedYPosition, 
                spawnPoint.position.z
                
            );

            Quaternion spawnRotation = Quaternion.Euler(customRotationEuler);
            GameObject newPile = Instantiate(snowPilePrefab, spawnPosition, spawnRotation);
            newPile.transform.localScale = customScale;

            snowPilesLeft--;
        }
        
    }

    public int GetRemainingPiles()
    {
        return snowPilesLeft;
    }
}
