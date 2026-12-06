using UnityEngine;
using UnityEngine.SceneManagement;

public class Zone2Entrance : MonoBehaviour
{
    [SerializeField] private string spawnPointID = "FromScene1";
    [SerializeField] private string sceneToLoad = "PersistenceTestScene";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        GameData.Instance.SpawnPointID = spawnPointID;

        SceneManager.LoadScene(sceneToLoad);
    }
}