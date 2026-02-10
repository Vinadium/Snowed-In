using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransferHub : MonoBehaviour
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