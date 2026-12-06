using UnityEngine;

public class SceneSpawnManager : MonoBehaviour
{
    [SerializeField] private Transform player;

    private void Start()
    {
        if (GameData.Instance == null)
            return;

        string spawnID = GameData.Instance.SpawnPointID;

        GameObject spawnPoint = GameObject.Find(spawnID);

        if (spawnPoint != null)
        {
            player.position = spawnPoint.transform.position;
            player.rotation = spawnPoint.transform.rotation;
        }
    }
}