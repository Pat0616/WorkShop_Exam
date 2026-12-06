using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button loadLocalSaveButton;
    [SerializeField] private Button loadAPISaveButton;
    [SerializeField] private Button exitButton;


    [Header("Game Scene")]
    [SerializeField] private string firstGameScene = "SnowLevel";


    [Header("API Status")]
    [SerializeField] private TMP_Text apiStatusText;


    [Header("Save Dependencies")]
    [SerializeField] private SaveDependencies dependencies;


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
        apiStatusText.text = "";


        // Assign button functions
        newGameButton.onClick.AddListener(
            NewGame
        );

        loadLocalSaveButton.onClick.AddListener(
            LoadLocalGame
        );

        loadAPISaveButton.onClick.AddListener(
            LoadAPIGame
        );

        exitButton.onClick.AddListener(
            ExitGame
        );
    }


    private void InitializeDependencies()
    {
        Debug.Log(
            "MainMenu: Initializing dependencies..."
        );


        // =====================================================
        // FIND PERSISTENT SAVE SYSTEM
        // =====================================================

        if (dependencies.saveSystem == null)
        {
            dependencies.saveSystem =
                FindFirstObjectByType<SaveSystem>();
        }


        // =====================================================
        // FIND PERSISTENT API CLIENT
        // =====================================================

        if (dependencies.gameAPIClient == null)
        {
            dependencies.gameAPIClient =
                FindFirstObjectByType<GameAPIClient>();
        }


        // =====================================================
        // VALIDATE
        // =====================================================

        if (dependencies.saveSystem == null)
        {
            Debug.LogError(
                "MainMenu: SaveSystem could not be found."
            );
        }


        if (dependencies.gameAPIClient == null)
        {
            Debug.LogError(
                "MainMenu: GameAPIClient could not be found."
            );
        }


        // =====================================================
        // ASSIGN REPOSITORIES
        // =====================================================

        localRepository =
            dependencies.saveSystem;

        apiRepository =
            dependencies.gameAPIClient;
    }


    // =========================================================
    // NEW GAME
    // =========================================================

    public void NewGame()
    {
        Debug.Log(
            "Starting New Game..."
        );


        // Delete existing local save.
        // This is a LOCAL-SAVE-SPECIFIC operation,
        // so we still use SaveSystem directly.
        if (dependencies.saveSystem != null)
        {
            dependencies.saveSystem.DeleteSave();
        }
        else
        {
            Debug.LogError(
                "Cannot delete local save. " +
                "SaveSystem is missing."
            );
        }


        // Reset GameData
        ResetGameData();


        // Load first game scene
        SceneManager.LoadScene(
            firstGameScene
        );
    }


    // =========================================================
    // LOAD LOCAL GAME
    // =========================================================

    public void LoadLocalGame()
    {
        if (localRepository == null)
        {
            Debug.LogError(
                "MainMenu: Local save repository is missing."
            );


            apiStatusText.text =
                "Local save system unavailable.";

            return;
        }


        // SaveExists() is specific to the local
        // SaveSystem, so check it directly.
        if (!dependencies.saveSystem.SaveExists())
        {
            Debug.Log(
                "No local save found."
            );


            apiStatusText.text =
                "No local save found.";

            return;
        }


        Debug.Log(
            "Loading LOCAL save..."
        );


        // Load through the repository interface.
        localRepository.LoadGame(
            GameData.Instance,
            OnLocalLoadComplete
        );
    }


    // =========================================================
    // LOCAL LOAD CALLBACK
    // =========================================================

    private void OnLocalLoadComplete(
        bool success)
    {
        if (success)
        {
            Debug.Log(
                "Local save loaded successfully."
            );


            apiStatusText.text = "";


            // GameData now contains the loaded data.
            SceneManager.LoadScene(
                firstGameScene
            );
        }
        else
        {
            Debug.LogError(
                "Local save load unsuccessful."
            );


            apiStatusText.text =
                "Local save load unsuccessful.";
        }
    }


    // =========================================================
    // LOAD API GAME
    // =========================================================

    public void LoadAPIGame()
    {
        if (apiRepository == null)
        {
            Debug.LogError(
                "MainMenu: API repository is missing."
            );


            apiStatusText.text =
                "API load unavailable.";

            return;
        }


        Debug.Log(
            "Loading API save..."
        );


        // Show loading message
        apiStatusText.text =
            "Loading...";


        // Prevent pressing the button multiple times
        loadAPISaveButton.interactable =
            false;


        // Load through the repository interface.
        apiRepository.LoadGame(
            GameData.Instance,
            OnAPILoadComplete
        );
    }


    // =========================================================
    // API LOAD CALLBACK
    // =========================================================

    private void OnAPILoadComplete(
        bool success)
    {
        if (success)
        {
            Debug.Log(
                "API save loaded successfully."
            );


            apiStatusText.text = "";


            // GameData now contains the API save.
            SceneManager.LoadScene(
                firstGameScene
            );
        }
        else
        {
            Debug.LogError(
                "API save load unsuccessful."
            );


            apiStatusText.text =
                "API load unsuccessful.";


            // Allow player to try again
            loadAPISaveButton.interactable =
                true;
        }
    }


    // =========================================================
    // RESET GAME DATA
    // =========================================================

    private void ResetGameData()
    {
        if (GameData.Instance == null)
        {
            Debug.LogError(
                "Cannot reset GameData. " +
                "GameData.Instance does not exist."
            );

            return;
        }


        GameData.Instance.hasPlayerData =
            false;


        // Player Stats
        GameData.Instance.Health =
            0;

        GameData.Instance.MaxHealth =
            0;

        GameData.Instance.AttackDamage =
            0;

        GameData.Instance.PlayerLevel =
            0;

        GameData.Instance.Experience =
            0;

        GameData.Instance.ExpThreshold =
            0;


        // Player Transform
        GameData.Instance.PlayerScale =
            Vector3.one;


        // World
        GameData.Instance.TimeOfDay =
            7f;


        // Scene Navigation
        GameData.Instance.SpawnPointID =
            "";


        Debug.Log(
            "GameData has been reset for a new game."
        );
    }


    // =========================================================
    // EXIT
    // =========================================================

    public void ExitGame()
    {
        Debug.Log(
            "Exiting Game..."
        );


        Application.Quit();
    }
}