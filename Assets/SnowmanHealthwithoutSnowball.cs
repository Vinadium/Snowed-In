using UnityEngine;
using System.Collections;

public class SnowmanHealthWithoutSnowball : MonoBehaviour
{
    public int health = 3;
    public SphereCollider spCollider;


    void Start()
    {
        spCollider = GetComponent<SphereCollider>();
        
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

}
