using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SpawnerForSnowpile : MonoBehaviour
{
    public GameObject snowballPrefab;
    public Transform spawnPoint;
    public float snowballForce = 5f;
    public XRBaseInteractor rightHandInteractor;

    private XRGrabInteractable grabInteractable;
    private bool hasSpawned = false;
    private GameObject lastSpawnedSnowball;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.selectExited.AddListener(OnSnowpileReleased);
        }
        else
        {
            Debug.LogError("XRGrabInteractable component not found on snowpile!");
        }
    }

    void OnSnowpileReleased(SelectExitEventArgs args)
    {
        if (!hasSpawned)
        {
            lastSpawnedSnowball = SpawnSnowball();
            Invoke(nameof(DelayedAutoGrab), 0.01f);
            hasSpawned = true;
            Invoke(nameof(ResetSpawnLock), 0.1f);
        }
    }

    GameObject SpawnSnowball()
    {
            GameObject snowball = Instantiate(snowballPrefab, spawnPoint.position, spawnPoint.rotation);
            Rigidbody rb = snowball.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.useGravity = false;
                rb.isKinematic = true;
            }

            return snowball;
    }

    void DelayedAutoGrab()
    {
        if (lastSpawnedSnowball == null) return;

        XRGrabInteractable snowballGrab = lastSpawnedSnowball.GetComponent<XRGrabInteractable>();
        Rigidbody rb = lastSpawnedSnowball.GetComponent<Rigidbody>();

            rightHandInteractor.interactionManager.SelectEnter(rightHandInteractor as IXRSelectInteractor, snowballGrab as IXRSelectInteractable);

            snowballGrab.selectExited.AddListener(OnSnowballReleased);
    }

    void OnSnowballReleased(SelectExitEventArgs args)
    {
        Rigidbody rb = lastSpawnedSnowball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }

        XRGrabInteractable snowballGrab = lastSpawnedSnowball.GetComponent<XRGrabInteractable>();
        snowballGrab.selectExited.RemoveListener(OnSnowballReleased);
    }

    void ResetSpawnLock()
    {
        hasSpawned = false;
    }
}
