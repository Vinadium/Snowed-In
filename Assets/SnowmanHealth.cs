using UnityEngine;
using System.Collections;

public class SnowmanHealth : MonoBehaviour
{
    public int health = 3;
    public GameObject snowballPrefab;
    public Transform throwPoint; // Where the snowball is thrown from
    public float throwForce = 10f;
    public SphereCollider spCollider;


    void Start()
    {
        spCollider = GetComponent<SphereCollider>();
        StartCoroutine(ThrowSnowballLoop());
    }

    void OnTriggerEnter(Collider other)
    {
        //if (other.gameObject.tag != "Ground" || other.gameObject.tag != "EnemySnowball")
        if(other.gameObject.tag == "SnowBall")
        {
            //Instantiate(breakEffect, transform.position, transform.rotation);
            health--;

            if (health < 1)
            {
                Destroy(gameObject);
            }

        }
        
    }


    IEnumerator ThrowSnowballLoop()
    {
        while (true)
        {
            ThrowSnowballAtPlayer();
            yield return new WaitForSeconds(4f); // Wait 2 seconds between throws
        }
    }

    void ThrowSnowballAtPlayer()
    {
        GameObject player = GameObject.FindWithTag("MainCamera"); // Use XR Origin main camera as target
        if (player == null || throwPoint == null) return;

        GameObject snowball = Instantiate(snowballPrefab, throwPoint.position, Quaternion.identity);
        Rigidbody rb = snowball.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 direction = (player.transform.position - throwPoint.position).normalized;
            rb.AddForce(direction * throwForce, ForceMode.Impulse);
        }
    }
}
