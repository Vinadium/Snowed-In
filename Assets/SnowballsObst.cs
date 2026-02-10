using UnityEngine;

public class SnowballsObst : MonoBehaviour
{
    public SphereCollider spCollider;
    public GameObject breakEffect;
    public GameObject mergedSnowballPrefab;

    public AudioClip hitSound;
    public AudioClip pickupSound;
    public AudioClip dropSound;

    private void Start()
    {
        spCollider = GetComponent<SphereCollider>();
    }

    void OnTriggerEnter(Collider other)
    {
        Instantiate(breakEffect, transform.position, transform.rotation);
        PlaySound(hitSound);
        Destroy(gameObject);
    }

    public void PickUp()
    {
        PlaySound(pickupSound);
    }

    public void Drop()
    {
        PlaySound(dropSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, transform.position);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Snowball"))
        {
            if (collision.gameObject.TryGetComponent<Snowball>(out Snowball snowball))
            {
                Vector3 spawnPosition = transform.position + Vector3.up * 0.2f;
                GameObject mergedSnowball = Instantiate(mergedSnowballPrefab, spawnPosition, Quaternion.identity);
            }

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
