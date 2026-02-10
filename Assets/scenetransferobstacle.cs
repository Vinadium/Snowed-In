using UnityEngine;
using UnityEngine.SceneManagement;

public class scenetransferobstacle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Snowball"))
        {
            SceneManager.LoadScene(""); //add name of obstacle course scene
        }
    }
}
