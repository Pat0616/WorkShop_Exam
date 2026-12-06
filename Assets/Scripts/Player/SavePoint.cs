using UnityEngine;

public class SavePoint : MonoBehaviour
{
    [SerializeField] private GameObject saveButton;

    private void Start()
    {
        // Hide the save button initially
        saveButton.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Player entered the save area
        saveButton.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Player left the save area
        saveButton.SetActive(false);
    }
}