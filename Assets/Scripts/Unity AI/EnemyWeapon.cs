using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{

    public EnemyStatus dinoStatus;
    public bool damageValidation = false;



    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (dinoStatus.Health > 0 && damageValidation)
            {
                if (other.TryGetComponent<PlayerStats>(out var player))
                {
                    Debug.Log("Player Took Damage");
                    player.TakeDamage(dinoStatus.AttackDamage);
                }
            }

        }
    }

    public void DamageValidate()
    {
        damageValidation = true;
    }

    public void DamageInvalidate()
    {
        damageValidation = false;
    }

}
