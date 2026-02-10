using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowmanMovementAlt : MonoBehaviour {

    public float speed = 4f;

    void Start()
    {
       
    }

    void Update()
    {
        transform.position = new Vector3(Mathf.PingPong(Time.time * speed, 15), transform.position.y, transform.position.z);
    }

}
