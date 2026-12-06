using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public interface ISaveRepository
{
    void SaveGame(GameData data, Action<bool> onComplete);
    void LoadGame(GameData data, Action<bool> onComplete);

    //All Sub Classes must implement the same interface in accordance to the Repository Design Pattern
    // This allows for the SaveSystem to be decoupled from the actual implementation of the save system, allowing for different save system to be implemented
}
