using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GameAPIClient : MonoBehaviour, ISaveRepository
{
    [Header("API Settings")]
    [SerializeField]
    private string apiBaseUrl = "";

    //Dependencies
    [SerializeField]
    private DeviceIdentity deviceIdentity;
    [SerializeField]
    private GameJsonSerializer jsonSerializer;


    //Interface Implementation of ISaveRepository
    public void SaveGame(GameData data, Action<bool> onComplete)
    {
        StartCoroutine(
            SaveToAPICoroutine(
                data,
                onComplete
            )
        );
    }

    public void LoadGame(GameData data, Action<bool> onComplete)
    {
        StartCoroutine(
            LoadFromAPICoroutine(
                data,
                onComplete
            )
        );
    }







    // =========================================================
    // INITIALIZATION
    // =========================================================

    private void Awake()
    {
        // Keep API client alive between scenes.
        DontDestroyOnLoad(gameObject);
    }

    // =========================================================
    // SAVE TO API
    // =========================================================

    private IEnumerator SaveToAPICoroutine(GameData data, Action<bool> onComplete)
    {
        // Make sure the supplied GameData exists.
        if (data == null)
        {
            Debug.LogError(
                "GameAPIClient: GameData does not exist."
            );

            onComplete?.Invoke(false);

            yield break;
        }


        // Make sure dependencies exist.
        if (deviceIdentity == null)
        {
            Debug.LogError(
                "GameAPIClient: DeviceIdentity is missing."
            );

            onComplete?.Invoke(false);

            yield break;
        }


        if (jsonSerializer == null)
        {
            Debug.LogError(
                "GameAPIClient: GameJsonSerializer is missing."
            );

            onComplete?.Invoke(false);

            yield break;
        }


        // =====================================================
        // CREATE SAVE DATA
        // =====================================================

        APISaveRequest requestData =
            new APISaveRequest
            {
                deviceId =
                    deviceIdentity.DeviceId,

                saveData =
                    new GameSaveData
                    {
                        health =
                            data.Health,

                        maxHealth =
                            data.MaxHealth,

                        attackDamage =
                            data.AttackDamage,

                        playerLevel =
                            data.PlayerLevel,

                        experience =
                            data.Experience,

                        expThreshold =
                            data.ExpThreshold,

                        playerScale =
                            new PlayerScaleData
                            {
                                x =
                                    data.PlayerScale.x,

                                y =
                                    data.PlayerScale.y,

                                z =
                                    data.PlayerScale.z
                            },

                        timeOfDay =
                            data.TimeOfDay
                    }
            };


        // =====================================================
        // SERIALIZE
        // =====================================================

        string json =
            jsonSerializer.Serialize(
                requestData
            );


        Debug.Log(
            "Sending save to API:"
        );

        Debug.Log(json);


        // =====================================================
        // CREATE HTTP REQUEST
        // =====================================================

        using (UnityWebRequest request =
               new UnityWebRequest(
                   apiBaseUrl + "/save",
                   "POST"))
        {
            byte[] bodyRaw =
                System.Text.Encoding.UTF8.GetBytes(
                    json
                );


            request.uploadHandler =
                new UploadHandlerRaw(
                    bodyRaw
                );


            request.downloadHandler =
                new DownloadHandlerBuffer();


            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );


            // =================================================
            // SEND REQUEST
            // =================================================

            yield return request.SendWebRequest();


            // =================================================
            // SUCCESS
            // =================================================

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                Debug.Log(
                    "API Save Successful!"
                );


                Debug.Log(
                    "API Response: " +
                    request.downloadHandler.text
                );


                onComplete?.Invoke(true);
            }


            // =================================================
            // FAILURE
            // =================================================

            else
            {
                Debug.LogError(
                    "API Save Failed: " +
                    request.error
                );


                Debug.LogError(
                    "Response: " +
                    request.downloadHandler.text
                );


                onComplete?.Invoke(false);
            }
        }
    }


    // =========================================================
    // LOAD FROM API
    // =========================================================

    private IEnumerator LoadFromAPICoroutine(GameData data, Action<bool> onComplete)
    {
        // Make sure the supplied GameData exists.
        if (data == null)
        {
            Debug.LogError(
                "GameAPIClient: GameData does not exist."
            );

            onComplete?.Invoke(false);

            yield break;
        }


        // Make sure dependencies exist.
        if (deviceIdentity == null)
        {
            Debug.LogError(
                "GameAPIClient: DeviceIdentity is missing."
            );

            onComplete?.Invoke(false);

            yield break;
        }


        if (jsonSerializer == null)
        {
            Debug.LogError(
                "GameAPIClient: GameJsonSerializer is missing."
            );

            onComplete?.Invoke(false);

            yield break;
        }


        // =====================================================
        // CREATE LOAD URL
        // =====================================================

        string url =
            apiBaseUrl +
            "/load/" +
            UnityWebRequest.EscapeURL(
                deviceIdentity.DeviceId
            );


        // =====================================================
        // CREATE HTTP REQUEST
        // =====================================================

        using (UnityWebRequest request =
               UnityWebRequest.Get(url))
        {
            // Send request.
            yield return request.SendWebRequest();


            // =================================================
            // HTTP REQUEST SUCCESS
            // =================================================

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                Debug.Log(
                    "API Load Successful!"
                );


                string json =
                    request.downloadHandler.text;


                Debug.Log(
                    "API Response:"
                );

                Debug.Log(json);


                // =================================================
                // DESERIALIZE
                // =================================================

                APIResponse response =
                    jsonSerializer.Deserialize<APIResponse>(
                        json
                    );


                // =================================================
                // VALIDATE RESPONSE
                // =================================================

                if (response != null &&
                    response.success &&
                    response.save != null &&
                    response.save.save_data != null)
                {
                    // Apply API save to supplied GameData.
                    ApplySaveData(
                        data,
                        response.save.save_data
                    );


                    Debug.Log(
                        "API save data successfully applied."
                    );


                    onComplete?.Invoke(true);
                }


                // =================================================
                // INVALID API RESPONSE
                // =================================================

                else
                {
                    Debug.LogError(
                        "API response was unsuccessful or invalid."
                    );


                    onComplete?.Invoke(false);
                }
            }


            // =====================================================
            // HTTP REQUEST FAILED
            // =====================================================

            else
            {
                Debug.LogError(
                    "API Load Failed: " +
                    request.error
                );


                Debug.LogError(
                    "Response: " +
                    request.downloadHandler.text
                );


                onComplete?.Invoke(false);
            }
        }
    }


    // =========================================================
    // APPLY API SAVE DATA
    // =========================================================

    private void ApplySaveData(GameData data, GameSaveData saveData)
    {
        if (data == null)
        {
            Debug.LogError(
                "GameAPIClient: GameData does not exist."
            );

            return;
        }


        // =====================================================
        // PLAYER STATS
        // =====================================================

        data.Health =
            saveData.health;

        data.MaxHealth =
            saveData.maxHealth;

        data.AttackDamage =
            saveData.attackDamage;

        data.PlayerLevel =
            saveData.playerLevel;

        data.Experience =
            saveData.experience;

        data.ExpThreshold =
            saveData.expThreshold;


        // =====================================================
        // PLAYER SCALE
        // =====================================================

        data.PlayerScale =
            new Vector3(
                saveData.playerScale.x,
                saveData.playerScale.y,
                saveData.playerScale.z
            );


        // =====================================================
        // WORLD TIME
        // =====================================================

        data.TimeOfDay =
            saveData.timeOfDay;


        // Tell PlayerStats that save data exists.
        data.hasPlayerData = true;
    }


    // =========================================================
    // DATA TRANSFER OBJECTS
    // =========================================================

    [Serializable]
    private class APISaveRequest
    {
        public string deviceId;
        public GameSaveData saveData;
    }


    [Serializable]
    private class APIResponse
    {
        public bool success;
        public string message;
        public APISaveResponseData save;
    }


    [Serializable]
    private class APISaveResponseData
    {
        public int id;
        public string device_id;
        public GameSaveData save_data;
        public string created_at;
    }


    [Serializable]
    private class GameSaveData
    {
        public int health;
        public int maxHealth;
        public int attackDamage;
        public int playerLevel;
        public int experience;
        public int expThreshold;

        public PlayerScaleData playerScale;

        public float timeOfDay;
    }


    [Serializable]
    private class PlayerScaleData
    {
        public float x;
        public float y;
        public float z;
    }
}