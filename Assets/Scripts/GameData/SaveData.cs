using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    // Player Stats
    public int Health;
    public int MaxHealth;
    public int AttackDamage;
    public int PlayerLevel;
    public int Experience;
    public int ExpThreshold;

    // Player Transform
    public Vector3 PlayerScale;

    // World
    public float TimeOfDay;
}