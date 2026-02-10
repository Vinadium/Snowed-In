using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public TimerManager timerManager;
    public AudioClip startSound;
    public AudioClip endSound;
    public bool isStartPlate = true; // Toggle in inspector to determine behavior

    private AudioSource audioSource;

    private void Start()
    {
        Debug.Log("PressurePlate Start called.");

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.Log("No AudioSource found. Adding one.");
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            Debug.Log("AudioSource found.");
        }
    }

    // Call this method from the XR button
    public void OnButtonPressed()
    {
        Debug.Log("Button pressed via XR interaction.");

        if (timerManager == null)
        {
            Debug.LogWarning("TimerManager not assigned.");
            return;
        }

        if (isStartPlate)
        {
            Debug.Log("StartPlate triggered. Starting timer.");
            timerManager.StartTimer();
            PlaySound(startSound);
        }
        else
        {
            Debug.Log("EndPlate triggered. Stopping timer.");
            timerManager.StopTimer();
            PlaySound(endSound);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            Debug.Log($"Playing sound: {clip.name}");
            audioSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning("Attempted to play a sound, but clip or audioSource is null.");
        }
    }
}
