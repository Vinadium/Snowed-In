using UnityEngine;
using UnityEngine.SceneManagement;

public class scenetransfertut : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Snowball"))
        {
            SceneManager.LoadScene("QFTutorialScene");
        }
    }
}
