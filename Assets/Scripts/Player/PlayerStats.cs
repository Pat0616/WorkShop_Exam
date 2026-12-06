using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    [Header("Player Stats")]
    public int Health;
    [SerializeField] int MaxHealth;
    public int AttackDamage;
    public int PlayerLevel;
    [SerializeField] int Experience;
    [SerializeField] int ExpThreshold;
    [SerializeField] float TransformScaling = 0.05f;


    [Header("Level Up Bonus")]
    public int HealthBonus = 400;
    public int AttackDamageBonus = 3;


    [Header("Health Regeneration")]
    public float regenerationDelay = 10f;
    public float regenerationPercent = 0.04f;


    [Header("Combat Timer")]
    [SerializeField] private float combatCooldown = 7f;


    [Header("References")]
    public PlayerMovement _playerMovement;
    public Transform _player;
    public HealthBar healthBar;
    public ExpBar expBar;


    // =========================================================
    // HEALTH REGENERATION / COMBAT
    // =========================================================

    // IMPORTANT:
    // Other scripts use this to determine whether the player
    // is currently in combat.
    //
    // true  = player was recently attacked
    // false = player has been out of combat for 7 seconds
    public bool hasTakenDamage = false;

    // Tracks time since the MOST RECENT hit.
    private float timeSinceLastDamage = 0f;

    // Allows fractional regeneration to accumulate
    // until it reaches a whole number.
    private float regenerationAccumulator = 0f;


    // Events
    public event Action OnDeath;


    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        // Check if this is a new game
        // or if player data already exists.
        if (GameData.Instance.hasPlayerData)
        {
            LoadPlayerData();
        }
        else
        {
            InitializeNewPlayer();
        }

        if(_playerMovement != null)
        {
            _playerMovement.ScaleSpeedByLevel(PlayerLevel);
        }

        UpdateUI();
    }


    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // -----------------------------------------------------
        // Desktop Testing
        // -----------------------------------------------------

        if (Input.GetKeyDown(KeyCode.R))
        {
            LevelUp();
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            LevelingTest();
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            TakeDamage(100);
        }


        // -----------------------------------------------------
        // COMBAT
        // -----------------------------------------------------

        UpdateCombatTimer();


        // -----------------------------------------------------
        // HEALTH REGENERATION
        // -----------------------------------------------------

        RegenerateHealth();


        // Update health bar
        healthBar.SetHealth(Health);
    }


    // =========================================================
    // INITIALIZATION
    // =========================================================

    void InitializeNewPlayer()
    {
        // Use the values configured in the Inspector
        Health = MaxHealth;
        Experience = 0;


        // Save the initial player data
        GameData.Instance.Health = Health;
        GameData.Instance.MaxHealth = MaxHealth;
        GameData.Instance.AttackDamage = AttackDamage;
        GameData.Instance.PlayerLevel = PlayerLevel;
        GameData.Instance.Experience = Experience;
        GameData.Instance.ExpThreshold = ExpThreshold;


        // Save the initial dinosaur size
        GameData.Instance.PlayerScale = transform.localScale;


        // Tell GameData that player data now exists
        GameData.Instance.hasPlayerData = true;
    }


    void LoadPlayerData()
    {
        // Load player stats
        Health = GameData.Instance.Health;
        MaxHealth = GameData.Instance.MaxHealth;
        AttackDamage = GameData.Instance.AttackDamage;
        PlayerLevel = GameData.Instance.PlayerLevel;
        Experience = GameData.Instance.Experience;
        ExpThreshold = GameData.Instance.ExpThreshold;


        // Load dinosaur size
        transform.localScale = GameData.Instance.PlayerScale;
    }


    void UpdateUI()
    {
        healthBar.SetMaxHealth(MaxHealth);
        healthBar.SetHealth(Health);

        expBar.SetExpThreshold(ExpThreshold);
        expBar.SetExp(Experience);
    }


    // =========================================================
    // SAVE DATA
    // =========================================================

    public void SavePlayerData()
    {
        GameData.Instance.Health = Health;
        GameData.Instance.MaxHealth = MaxHealth;
        GameData.Instance.AttackDamage = AttackDamage;
        GameData.Instance.PlayerLevel = PlayerLevel;
        GameData.Instance.Experience = Experience;
        GameData.Instance.ExpThreshold = ExpThreshold;


        // Save dinosaur size
        GameData.Instance.PlayerScale = transform.localScale;
    }


    // =========================================================
    // DAMAGE
    // =========================================================

    public void TakeDamage(int damage)
    {
        // Don't take damage after death
        if (Health <= 0)
            return;


        Health -= damage;


        // Prevent health from going below zero
        if (Health <= 0)
        {
            Health = 0;

            SavePlayerData();

            healthBar.SetHealth(Health);

            OnDeath?.Invoke();

            return;
        }


        // =====================================================
        // PLAYER HAS BEEN ATTACKED
        // =====================================================

        hasTakenDamage = true;


        // Reset the timer.
        //
        // This means that every new hit gives the player
        // another 7 seconds before leaving combat and another
        // 10 seconds before regeneration begins.
        timeSinceLastDamage = 0f;


        // Reset accumulated regeneration
        regenerationAccumulator = 0f;


        SavePlayerData();

        healthBar.SetHealth(Health);
    }


    // =========================================================
    // COMBAT TIMER
    // =========================================================

    void UpdateCombatTimer()
    {
        // Player is not currently considered in combat.
        //
        // IMPORTANT:
        // We still allow RegenerateHealth() to use
        // timeSinceLastDamage after this becomes false.
        if (!hasTakenDamage)
            return;


        // Count time since the most recent hit
        timeSinceLastDamage += Time.deltaTime;


        // -----------------------------------------------------
        // EXIT COMBAT AFTER 7 SECONDS
        // -----------------------------------------------------

        if (timeSinceLastDamage >= combatCooldown)
        {
            hasTakenDamage = false;


            Debug.Log(
                "Player is no longer in combat."
            );
        }
    }


    // =========================================================
    // EXPERIENCE
    // =========================================================

    public void GainExperience(int amount)
    {
        Experience += amount;


        while (Experience >= ExpThreshold)
        {
            Experience -= ExpThreshold;

            LevelUp();
        }


        SavePlayerData();

        expBar.SetExp(Experience);
    }


    // =========================================================
    // LEVEL UP
    // =========================================================

    public void LevelUp()
    {
        PlayerLevel++;


        // Increase maximum health
        MaxHealth += HealthBonus;


        // Increase attack damage
        AttackDamage += AttackDamageBonus;


        // Fully recover health after leveling up
        Health = MaxHealth;


        // Increase experience requirement
        ExpThreshold =
            Mathf.RoundToInt(ExpThreshold * 1.5f);


        // Increase dinosaur size
        _player.localScale +=
            Vector3.one * TransformScaling;

        _playerMovement.ScaleSpeedByLevel(PlayerLevel);

        // Save all updated data
        SavePlayerData();


        // Update UI
        UpdateUI();


        Debug.Log(
            "LEVEL UP!\n" +
            "Level: " + PlayerLevel + "\n" +
            "Max Health: " + MaxHealth + "\n" +
            "Current Health: " + Health + "\n" +
            "Attack Damage: " + AttackDamage + "\n" +
            "Scale: " + _player.localScale
        );
    }


    // =========================================================
    // CONSUME MOB
    // =========================================================

    public void ConsumeMob()
    {
        // Recover 20% of maximum health
        Health +=
            Mathf.RoundToInt(MaxHealth * 0.20f);


        // Don't exceed maximum health
        Health =
            Mathf.Min(Health, MaxHealth);


        SavePlayerData();

        healthBar.SetHealth(Health);
    }


    // =========================================================
    // HEALTH REGENERATION
    // =========================================================

     public void RegenerateHealth()
    {
        // Already at full health
        if (Health >= MaxHealth)
            return;


        // -----------------------------------------------------
        // IMPORTANT:
        //
        // We DO NOT check hasTakenDamage here.
        //
        // hasTakenDamage is only responsible for determining
        // whether the player is in combat.
        //
        // Regeneration uses timeSinceLastDamage instead.
        // -----------------------------------------------------

        // Only begin regeneration after the regeneration delay
        // has passed since the most recent hit.
        if (hasTakenDamage)
            return;


        // -----------------------------------------------------
        // CALCULATE REGENERATION
        // -----------------------------------------------------

        float regenerationPerSecond =
            MaxHealth * regenerationPercent;


        // Accumulate fractional health
        regenerationAccumulator +=
            regenerationPerSecond * Time.deltaTime;


        // -----------------------------------------------------
        // CONVERT FRACTIONAL HEALTH INTO WHOLE HEALTH
        // -----------------------------------------------------

        if (regenerationAccumulator >= 1f)
        {
            int healthToRecover =
                Mathf.FloorToInt(regenerationAccumulator);


            Health += healthToRecover;


            // Don't exceed maximum health
            Health =
                Mathf.Min(Health, MaxHealth);


            // Remove converted health
            regenerationAccumulator -=
                healthToRecover;


            SavePlayerData();

            healthBar.SetHealth(Health);
        }


        // -----------------------------------------------------
        // FULL HEALTH
        // -----------------------------------------------------

        if (Health >= MaxHealth)
        {
            Health = MaxHealth;


            // Reset combat state
            hasTakenDamage = false;


            // Reset timers
            timeSinceLastDamage = 0f;
            regenerationAccumulator = 0f;


            SavePlayerData();


            Debug.Log(
                "Player health fully regenerated."
            );
        }
    }

    public void FasterRegenerateHealth()
    {
        // Already at full health
        if (Health >= MaxHealth)
            return;
        if (hasTakenDamage)
            return;


        // -----------------------------------------------------
        // CALCULATE REGENERATION
        // -----------------------------------------------------

        float regenerationPerSecond =
            MaxHealth * 0.1f;


        // Accumulate fractional health
        regenerationAccumulator +=
            0.1f * Time.deltaTime;


        // -----------------------------------------------------
        // CONVERT FRACTIONAL HEALTH INTO WHOLE HEALTH
        // -----------------------------------------------------

        if (regenerationAccumulator >= 1f)
        {
            int healthToRecover =
                Mathf.FloorToInt(regenerationAccumulator);


            Health += healthToRecover;


            // Don't exceed maximum health
            Health =
                Mathf.Min(Health, MaxHealth);


            // Remove converted health
            regenerationAccumulator -=
                healthToRecover;


            SavePlayerData();

            healthBar.SetHealth(Health);
        }
    }



    // =========================================================
    // FULL HEAL
    // =========================================================

    public void FullyHealPlayer()
    {
        // Cannot fully heal while still in combat.
        //
        // Your SaveGameHandler relies on this behavior.
        if (hasTakenDamage)
            return;


        Health = MaxHealth;


        SavePlayerData();

        UpdateUI();


        Debug.Log(
            "Player fully healed."
        );
    }


    // =========================================================
    // TESTING
    // =========================================================

    public void LevelingTest()
    {
        GainExperience(300);
    }


}