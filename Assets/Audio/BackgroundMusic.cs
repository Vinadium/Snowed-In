using UnityEngine;

public class BackgroundMusic : MonoBehaviour {
    private void Awake() {
    DontDestroyOnLoad(gameObject);
    AudioSource audio = GetComponent<AudioSource>();

    if (audio != null && !audio.isPlaying)
    {
        audio.Play();
        Debug.Log("Music started playing: " + audio.isPlaying);
    }
}

}