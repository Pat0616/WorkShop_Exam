using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Player Stats")]
    public int Health;
    public int MaxHealth;
    public int AttackDamage;
    public int PlayerLevel;
    public int Experience;
    public int ExpThreshold;

    [Header("Player Transform")]
    public Vector3 PlayerScale = Vector3.one;

    [Header("World")]
    public float TimeOfDay =7f;

    [Header("Scene Navigation")]
    public string SpawnPointID;

    public bool hasPlayerData;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        Debug.Log(
            "GameData initialized. Current TimeOfDay: " +
            TimeOfDay
        );
    }
}