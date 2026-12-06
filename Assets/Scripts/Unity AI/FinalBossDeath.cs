using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinalBossDeath : MonoBehaviour
{
    public GameObject gameWonPanel;
    public EnemyStatus enemyStatus;

    public bool gameWon = false;

    void FixedUpdate()
    {
        CheckBossDeath();
    }

    private void CheckBossDeath()
    {
        if (enemyStatus.Health <= 0 && !gameWon)
        {
            gameWon = true;

            StartCoroutine(ShowVictoryScreen());
        }
    }

    private IEnumerator ShowVictoryScreen()
    {
        // Wait 5 seconds
        yield return new WaitForSeconds(5f);

        // Show victory panel
        gameWonPanel.SetActive(true);
    }


}
