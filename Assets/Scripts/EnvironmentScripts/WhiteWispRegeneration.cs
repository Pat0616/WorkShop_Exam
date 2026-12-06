using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhiteWispRegeneration : MonoBehaviour
{
    // if the player is in the white wisp hitbox, and the player is out of combat: The player will be able to regenerate
    void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if (playerStats != null && !playerStats.hasTakenDamage)
            {
                Debug.Log("Player is in White Wisp Hitbox and out of combat, regenerating health.");
                playerStats.FasterRegenerateHealth();
            }
        }
    }
}
