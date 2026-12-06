using System;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour, ISaveRepository
{
    private string SavePath =>
        Path.Combine(
            Application.persistentDataPath,
            "save.json"
        );


    //Interface Implementation of ISaveRepository


    public void SaveGame(GameData data, Action<bool> onComplete)
    {
        if (data == null)
        {
            Debug.LogError(
                "SaveSystem: GameData does not exist."
            );

            onComplete?.Invoke(false);
            return;
        }


        SaveData saveData = new SaveData();


        // Player Stats
        saveData.Health =
            data.Health;

        saveData.MaxHealth =
            data.MaxHealth;

        saveData.AttackDamage =
            data.AttackDamage;

        saveData.PlayerLevel =
            data.PlayerLevel;

        saveData.Experience =
            data.Experience;

        saveData.ExpThreshold =
            data.ExpThreshold;


        // Player Transform
        saveData.PlayerScale =
            data.PlayerScale;


        // World
        saveData.TimeOfDay =
            data.TimeOfDay;


        // Convert to JSON
        string json =
            JsonUtility.ToJson(
                saveData,
                true
            );


        // Write JSON to file
        File.WriteAllText(
            SavePath,
            json
        );


        Debug.Log(
            "Game saved!"
        );

        Debug.Log(
            "Save location: " +
            SavePath
        );


        // Tell caller the save succeeded
        onComplete?.Invoke(true);
    }

    public void LoadGame(GameData data, Action<bool> onComplete)
    {
        if (data == null)
        {
            Debug.LogError(
                "SaveSystem: GameData does not exist."
            );

            onComplete?.Invoke(false);
            return;
        }


        if (!File.Exists(SavePath))
        {
            Debug.Log(
                "No save file found."
            );

            onComplete?.Invoke(false);
            return;
        }


        // Read JSON
        string json =
            File.ReadAllText(
                SavePath
            );


        // Convert JSON into SaveData
        SaveData saveData =
            JsonUtility.FromJson<SaveData>(
                json
            );


        if (saveData == null)
        {
            Debug.LogError(
                "SaveSystem: Save data is invalid."
            );

            onComplete?.Invoke(false);
            return;
        }


        // Player Stats
        data.Health =
            saveData.Health;

        data.MaxHealth =
            saveData.MaxHealth;

        data.AttackDamage =
            saveData.AttackDamage;

        data.PlayerLevel =
            saveData.PlayerLevel;

        data.Experience =
            saveData.Experience;

        data.ExpThreshold =
            saveData.ExpThreshold;


        // Player Transform
        data.PlayerScale =
            saveData.PlayerScale;


        // World
        data.TimeOfDay =
            saveData.TimeOfDay;


        data.hasPlayerData = true;


        Debug.Log(
            "Game loaded!"
        );


        // Tell caller the load succeeded
        onComplete?.Invoke(true);
    }



    //Local Save Specific Methods
    
    // =========================================================
    // SAVE EXISTS
    // =========================================================

    public bool SaveExists()
    {
        return File.Exists(
            SavePath
        );
    }


    // =========================================================
    // DELETE SAVE
    // =========================================================

    public void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);

            Debug.Log(
                "Save deleted."
            );
        }
    }
}