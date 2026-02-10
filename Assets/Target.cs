using UnityEngine;

public class Target : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Snowball"))
        {
            Destroy(gameObject);
            Destroy(collision.gameObject);
            ScoreManager.instance.AddPoint();
            randomSpawn.instance.spawn();
        }
    }

}
