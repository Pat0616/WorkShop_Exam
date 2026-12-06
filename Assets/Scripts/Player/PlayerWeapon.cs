using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    public PlayerStats playerStats;
    public PlayerCombat playerCombat;

    public int damage;

    void Start()
    {
        playerStats = GetComponentInParent<PlayerStats>();
        playerCombat = GetComponentInParent<PlayerCombat>();
        damage = playerStats.AttackDamage;
    }

    

    void FixedUpdate()
    {
        UpdateDamageStat();
    }

    void OnTriggerStay(Collider other)
    {   
        
        if (!playerCombat.hitboxEnabled) { return; }
        Debug.Log("Player Tried An Attack");

        Debug.Log("PlayerMelee: OnTriggerStay with " + other.gameObject.name);
        EnemyStatus enemy = other.GetComponent<EnemyStatus>();
        if (enemy != null)
        {
            if(enemy.Health <= 0 && !enemy.hasGivenExp)
            {
                enemy.hasGivenExp = true;
                playerStats.GainExperience(enemy.ExperiencePoints);
                playerStats.ConsumeMob();
                UpdateDamageStat();
            }
            enemy.TakeDamage(damage);
            Debug.Log("Player Bite Damage: " + damage);
        }
    }

    void UpdateDamageStat()
    {
        if (playerStats != null) return;
        damage = playerStats.AttackDamage;
    }

}
