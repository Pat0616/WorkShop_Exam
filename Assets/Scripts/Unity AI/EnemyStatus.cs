using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyStatus : MonoBehaviour
{
    public AiStats entityStats;

    public string Name;
    public int Health;
    public int MaxHealth;
    public int AttackDamage;
    public int ExperiencePoints;

    public int Level;
    public float Speed;

    public HealthBar healthBar;

    public bool hasGivenExp;
    public bool isAttacked;

    [Header("Health Regeneration")]
    public float attackResetTime = 10f;
    public float regenerationDelay = 20f;
    public int regenerationAmount = 20;
    public float regenerationInterval = 1f;

    private Coroutine healthRegenerationCoroutine;

    void Start()
    {
        Name = entityStats.Name;
        Health = entityStats.Health;
        MaxHealth = entityStats.MaxHealth;
        AttackDamage = entityStats.AttackDamage;
        ExperiencePoints = entityStats.ExperiencePoints;
        Level = entityStats.Level;
        Speed = entityStats.Speed;

        healthBar.SetMaxHealth(MaxHealth);
        healthBar.SetHealth(Health);
    }

    private void Update()
    {
        healthBar.SetHealth(Health);
    }

    public void TakeDamage(int damage)
    {
        // Reduce health
        Health -= damage;

        // Prevent health from going below zero
        Health = Mathf.Max(Health, 0);

        // The enemy has been attacked
        isAttacked = true;

        // Stop the previous regeneration timer
        if (healthRegenerationCoroutine != null)
        {
            StopCoroutine(healthRegenerationCoroutine);
        }

        // Start a new timer
        healthRegenerationCoroutine =
            StartCoroutine(HealthRegenerationRoutine());
    }

    IEnumerator HealthRegenerationRoutine()
    {
        // Wait 10 seconds after the most recent attack
        yield return new WaitForSeconds(attackResetTime);

        // No attack occurred during the 10 seconds
        isAttacked = false;

        // Wait another 20 seconds before regeneration starts
        yield return new WaitForSeconds(regenerationDelay);

        // Start regenerating health
        while (Health < MaxHealth)
        {
            // Safety check
            if (isAttacked)
            {
                yield break;
            }

            // Recover health
            Health += regenerationAmount;

            // Prevent health from exceeding MaxHealth
            Health = Mathf.Min(Health, MaxHealth);

            // Wait before regenerating again
            yield return new WaitForSeconds(regenerationInterval);
        }

        // Health is full
        healthRegenerationCoroutine = null;
    }
}

