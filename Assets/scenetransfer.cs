using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransfer: MonoBehaviour
{
    public string targetScene;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Snowball") && !string.IsNullOrEmpty(targetScene))
        {
            SceneManager.LoadScene(targetScene);
        }
    }
}