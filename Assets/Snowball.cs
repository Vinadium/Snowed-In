using UnityEngine;

public class Snowball : MonoBehaviour
{
    public SphereCollider spCollider;
    public GameObject breakEffect;
    
    public AudioClip hitSound;
    public AudioClip pickupSound;
    public AudioClip dropSound;

    private void Start()
    {
        spCollider = GetComponent<SphereCollider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (tag != "Player" && tag != "MainCamera")
        {
            Instantiate(breakEffect, transform.position, transform.rotation);
            PlaySound(hitSound);
            Destroy(gameObject);
        }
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

}