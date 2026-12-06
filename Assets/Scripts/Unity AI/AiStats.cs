using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AiStats", menuName = "AIData")]
public class AiStats : ScriptableObject
{
    public enum Type
    {
        Passive,
        Neutral,
        Hostile
    }

    public string Name;
    public int Health;
    public int MaxHealth;
    public int AttackDamage;
    public int ExperiencePoints;

    public int Level;
    public float Speed;

}
