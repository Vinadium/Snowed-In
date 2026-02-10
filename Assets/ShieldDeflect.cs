using UnityEngine;

public class ShieldDeflect : MonoBehaviour
{
    public float deflectForce = 5f;
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemySnowball"))
        {
            Rigidbody rb = collision.rigidbody;

            if (rb != null)
            {
                Vector3 reflectDir = Vector3.Reflect(rb.linearVelocity, collision.contacts[0].normal).normalized;
                rb.linearVelocity = reflectDir * deflectForce;

                collision.gameObject.tag = "SnowBall";
            }
        }
    }
}

