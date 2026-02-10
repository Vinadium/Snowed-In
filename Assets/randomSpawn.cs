using UnityEngine;
using UnityEngine.SceneManagement;

public class randomSpawn : MonoBehaviour
{
    public GameObject targetPrefab;
    public static randomSpawn instance;
    string scene;

    private void Awake()
    {
        instance = this;
        scene = SceneManager.GetActiveScene().name;
    }

    // Update is called once per frame
    public void spawn()
    {
        if (scene == "QFTutorialScene")
        {
            Vector3 randomSpawnPos = new Vector3(Random.Range(-6, 9), 1, Random.Range(-6, -4));
            Instantiate(targetPrefab, randomSpawnPos, Quaternion.identity);
        }
        else {
            Vector3 randomSpawnPos = new Vector3(Random.Range(-20, 21), 1, Random.Range(-16, -10));
            Instantiate(targetPrefab, randomSpawnPos, Quaternion.identity);
        }
    }

    public void Start()
    {
        Awake();
        spawn();
    }
}
