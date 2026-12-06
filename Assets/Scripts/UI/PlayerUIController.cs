using UnityEngine;
using System.Collections;

public class PlayerUIController : MonoBehaviour
{
    public PlayerStats playerStats;

    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject panel2;
    

    private void Start()
    {
        panel1.SetActive(false);
        panel2.SetActive(false);
    }

    void Update()
    {
        if(playerStats.Health <= 0)
        {
            GameOver();
        }
    }

    public void OpenPanel1()
    {
        panel1.SetActive(true);
    }

    public void ClosePanel1()
    {
        panel1.SetActive(false);
    }

    public void OpenPanel2()
    {
        panel2.SetActive(true);
    }

    public void ClosePanel2()
    {
        panel2.SetActive(false);
    }




    //=======================================================
    // Game Over
    //=======================================================

    public void GameOver()
    {
        StartCoroutine(GameOverDelay());
    }

    private IEnumerator GameOverDelay()
    {
        // Wait 5 seconds
        yield return new WaitForSeconds(5f);

        // Show Game Over panel
        panel1.SetActive(true);
    }

    //=======================================================
    // Congratulations You Beat The Game
    // Simply Call this function when the player has defeated the final boss
    //=======================================================

    public void GameWon()
    {
        panel2.SetActive(true);
    }
}