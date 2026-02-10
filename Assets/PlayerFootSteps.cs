using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    public AudioSource footstepAudio;
    public CharacterController characterController;

    private void Start()
    {
        if (footstepAudio == null)
        {
            footstepAudio = GetComponent<AudioSource>();
        }
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }
    }

    private void Update()
    {
        if (characterController != null && footstepAudio != null)
        {
            if (characterController.velocity.magnitude > 0.3f)
            {
                if (!footstepAudio.isPlaying)
                {
                    footstepAudio.Play();
                }
            }
            else
            {
                footstepAudio.Stop();
            }
        }
    }
}
