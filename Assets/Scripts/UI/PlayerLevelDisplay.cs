using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerLevelDisplay : MonoBehaviour
{
    public PlayerStats playerStats;
    [SerializeField] private TMP_Text levelTextMessage;

    // Update is called once per frame
    void Update()
    {
        levelTextMessage.text = "Lvl " + playerStats.PlayerLevel;  
    }
}
