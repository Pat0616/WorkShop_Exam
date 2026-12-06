using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToMenu : MonoBehaviour
{
    [Header("GoToMenu")]
    [SerializeField] private GameObject goMenuPanel;

    private void Start()
    {
        // Hide go menu panel when the scene starts
        goMenuPanel.SetActive(false);        
   }

    public void OpenGoMenuPanel()
    {
        goMenuPanel.SetActive(true);
    }

    public void CloseGoMenuPanel()
    {
        goMenuPanel.SetActive(false);
    }

    public void GoToMenuScene()
    {
        // Load the main menu scene
        SceneManager.LoadScene("MainMenu");
    }

}
