using UnityEngine;
using TMPro;
public class NotebookInteraction : MonoBehaviour
{
    [Header("UI References")]
    public GameObject readNoteText;
    public GameObject notebookPanel;
    private bool playerNearby = false;
    private bool notebookOpen = false;
    void Start()
    {
        readNoteText.SetActive(false);
        notebookPanel.SetActive(false);
    }
    void Update()
    {
        if (playerNearby && !notebookOpen && Input.GetKeyDown(KeyCode.E))
        {
            OpenNotebook();
        }
        if (notebookOpen &&
            (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)))
        {
            CloseNotebook();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            readNoteText.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            readNoteText.SetActive(false);
        }
    }
    void OpenNotebook()
    {
        notebookOpen = true;
        readNoteText.SetActive(false);
        notebookPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    void CloseNotebook()
    {
        notebookOpen = false;
        notebookPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}