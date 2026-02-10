using UnityEngine;
using System.Collections;

public class SnowballSpawner : MonoBehaviour
{
    public GameObject snowballPrefab;  // Assign the snowball prefab in the Inspector
    private Vector3 originalPosition;
    private bool hasMoved = false;

    void Start()
    {
        originalPosition = transform.position;
    }

    void Update()
    {
        if (!hasMoved && Vector3.Distance(transform.position, originalPosition) > 0.2f)
        {
            hasMoved = true;
            StartCoroutine(SpawnNewSnowball());
        }
    }

    IEnumerator SpawnNewSnowball()
    {
        yield return new WaitForSeconds(0.5f);

        GameObject newSnowball = Instantiate(snowballPrefab, originalPosition, Quaternion.identity);

        Rigidbody rb = newSnowball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }
    }
}