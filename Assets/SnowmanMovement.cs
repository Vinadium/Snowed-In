using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowmanMovement : MonoBehaviour {

    public float speed = 2.5f;

    void Start()
    {
       
    }

    void Update()
    {
        transform.position = new Vector3(Mathf.PingPong(Time.time * speed, 15), transform.position.y, transform.position.z);
    }

}
