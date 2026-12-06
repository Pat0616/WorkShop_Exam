using UnityEngine;
using System.Collections;
using System;
using TMPro;

public class SaveGameHandler : MonoBehaviour
{
    [Header("Save UI")]
    [SerializeField] private GameObject savePanel;
    [SerializeField] private TMP_Text saveMessageText;


    [Header("Save Dependencies")]
    [SerializeField] private SaveDependencies dependencies;


    [Header("Day Restart Timer")]
    [SerializeField] private float DayRestartTime = 5f;


    // =========================================================
    // REPOSITORIES
    // =========================================================

    private ISaveRepository localRepository;
    private ISaveRepository apiRepository;


    // =========================================================
    // DEPENDENCIES
    // =========================================================

    [Serializable]
    private class SaveDependencies
    {
        public PlayerStats playerStats;
        public SaveSystem saveSystem;
        public GameAPIClient gameAPIClient;
    }


    // =========================================================
    // INITIALIZATION
    // =========================================================

    private void Awake()
    {
        InitializeDependencies();
    }


    private void Start()
    {
        savePanel.SetActive(false);
        saveMessageText.text = "";
    }


    private void InitializeDependencies()
    {
        // =====================================================
        // PLAYER STATS
        // =====================================================

        // PlayerStats belongs to the current game scene.
        if (dependencies.playerStats == null)
        {
            dependencies.playerStats =
                FindFirstObjectByType<PlayerStats>();
        }


        // =====================================================
        // SAVE SYSTEM
        // =====================================================

        // SaveSystem persists from the Menu scene.
        if (dependencies.saveSystem == null)
        {
            dependencies.saveSystem =
                FindFirstObjectByType<SaveSystem>();
        }


        // =====================================================
        // API CLIENT
        // =====================================================

        // GameAPIClient persists from the Menu scene.
        if (dependencies.gameAPIClient == null)
        {
            dependencies.gameAPIClient =
                FindFirstObjectByType<GameAPIClient>();
        }


        // =====================================================
        // VALIDATE DEPENDENCIES
        // =====================================================

        if (dependencies.playerStats == null)
        {
            Debug.LogError(
                "SaveGameHandler: PlayerStats could not be found."
            );
        }


        if (dependencies.saveSystem == null)
        {
            Debug.LogError(
                "SaveGameHandler: SaveSystem could not be found."
            );
        }


        if (dependencies.gameAPIClient == null)
        {
            Debug.LogError(
                "SaveGameHandler: GameAPIClient could not be found."
            );
        }


        // =====================================================
        // ASSIGN REPOSITORIES
        // =====================================================

        if (dependencies.saveSystem != null)
        {
            localRepository =
                dependencies.saveSystem;
        }


        if (dependencies.gameAPIClient != null)
        {
            apiRepository =
                dependencies.gameAPIClient;
        }
    }


    // =========================================================
    // SAVE PANEL
    // =========================================================

    public void OpenSavePanel()
    {
        savePanel.SetActive(true);
        saveMessageText.text = "";
    }


    public void CloseSavePanel()
    {
        savePanel.SetActive(false);
        saveMessageText.text = "";
    }


    // =========================================================
    // LOCAL SAVE
    // =========================================================

    public void SaveLocalGame()
    {
        // Make sure dependencies exist.
        if (dependencies.playerStats == null ||
            localRepository == null)
        {
            Debug.LogError(
                "SaveGameHandler: Local save dependencies are missing."
            );


            saveMessageText.text =
                "Save system unavailable.";

            return;
        }


        // Cannot save while in combat.
        if (dependencies.playerStats.hasTakenDamage)
        {
            saveMessageText.text =
                "Cannot save while in combat! Please wait a few seconds.";

            return;
        }


        // =====================================================
        // PREPARE PLAYER DATA
        // =====================================================

        // Fully heal player.
        dependencies.playerStats.FullyHealPlayer();


        // Update GameData from PlayerStats.
        dependencies.playerStats.SavePlayerData();


        // Set spawn point.
        GameData.Instance.SpawnPointID =
            "ResetPoint";


        Debug.Log(
            "SpawnPoint ID set to: " +
            GameData.Instance.SpawnPointID
        );


        // =====================================================
        // SAVE THROUGH REPOSITORY
        // =====================================================

        saveMessageText.text =
            "Saving locally...";


        Debug.Log(
            "Saving game locally..."
        );


        localRepository.SaveGame(
            GameData.Instance,
            OnLocalSaveComplete
        );
    }


    // =========================================================
    // LOCAL SAVE CALLBACK
    // =========================================================

    private void OnLocalSaveComplete(
        bool success)
    {
        if (success)
        {
            Debug.Log(
                "Local game saved successfully."
            );


            saveMessageText.text =
                "Local Game Saved Successfully! " +
                "The Dino will take a quick rest.";


            ReloadSceneAfterDelay();
        }
        else
        {
            Debug.LogError(
                "Local game save unsuccessful."
            );


            saveMessageText.text =
                "Local Save unsuccessful.";
        }
    }


    // =========================================================
    // API SAVE
    // =========================================================

    public void SaveAPIGame()
    {
        // Make sure dependencies exist.
        if (dependencies.playerStats == null ||
            apiRepository == null)
        {
            Debug.LogError(
                "SaveGameHandler: API save dependencies are missing."
            );


            saveMessageText.text =
                "API Save unavailable.";

            return;
        }


        // Cannot save while in combat.
        if (dependencies.playerStats.hasTakenDamage)
        {
            saveMessageText.text =
                "Cannot save while in combat! Please wait a few seconds.";

            return;
        }


        // =====================================================
        // PREPARE PLAYER DATA
        // =====================================================

        // Fully heal player.
        dependencies.playerStats.FullyHealPlayer();


        // Update GameData from PlayerStats.
        dependencies.playerStats.SavePlayerData();


        // Set spawn point.
        GameData.Instance.SpawnPointID =
            "ResetPoint";


        Debug.Log(
            "SpawnPoint ID set to: " +
            GameData.Instance.SpawnPointID
        );


        // =====================================================
        // SAVE THROUGH REPOSITORY
        // =====================================================

        saveMessageText.text =
            "Saving to API...";


        Debug.Log(
            "Saving game to API..."
        );


        apiRepository.SaveGame(
            GameData.Instance,
            OnAPISaveComplete
        );
    }


    // =========================================================
    // API SAVE CALLBACK
    // =========================================================

    private void OnAPISaveComplete(
        bool success)
    {
        if (success)
        {
            Debug.Log(
                "API game saved successfully."
            );


            saveMessageText.text =
                "API Game Saved Successfully! " +
                "The Dino will take a quick rest.";


            ReloadSceneAfterDelay();
        }
        else
        {
            Debug.LogError(
                "API game save unsuccessful."
            );


            saveMessageText.text =
                "API Save unsuccessful! " +
                "Please check your connection.";
        }
    }


    // =========================================================
    // RELOAD SCENE
    // =========================================================

    public void ReloadSceneAfterDelay()
    {
        StartCoroutine(
            ReloadSceneCoroutine()
        );
    }


    private IEnumerator ReloadSceneCoroutine()
    {
        yield return new WaitForSeconds(
            DayRestartTime
        );


        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager
                .GetActiveScene()
                .name
        );
    }
}