using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator _animator;
    public PlayerStats _playerStats;
    public PlayerMovement _playerMovement;

    public bool hitboxEnabled;

    private void OnEnable()
    {
        _playerStats.OnDeath += HandlePlayerDeath;
    }


    private void OnDisable()
    {
        _playerStats.OnDeath -= HandlePlayerDeath;
    }


    void Update()
    {
        // Desktop Testing
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PressAttack();
        }
    }


    public void PressAttack()
    {
        _animator.SetTrigger("Attack");
    }


    private void HandlePlayerDeath()
    {
        _animator.SetBool("isDead", true);

        _playerMovement.isEnabled = false;
    }

    public void HitBoxEnabling()
    {
        hitboxEnabled = true;
    }

    public void HitBoxDisabling()
    {
        hitboxEnabled = false;
    }

}