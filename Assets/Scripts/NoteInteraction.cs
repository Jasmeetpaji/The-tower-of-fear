using UnityEngine;
public class NotebookInteraction : MonoBehaviour
{
    [Header("UI References")]
    public GameObject readNoteText;
    public GameObject notebookPanel;
    [Header("Page Audio")]
    public AudioSource pageAudioSource;
    public AudioClip pageOpenSound;
    public AudioClip pageCloseSound;
    private bool playerNearby = false;
    private bool notebookOpen = false;
    void Start()
    {
        readNoteText.SetActive(false);
        notebookPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (notebookOpen)
            {
                CloseNotebook();
            }
            else if (playerNearby)
            {
                OpenNotebook();
            }
        }
        if (notebookOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseNotebook();
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            if (!notebookOpen)
                readNoteText.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (!notebookOpen)
                readNoteText.SetActive(false);
        }
    }
    void OpenNotebook()
    {
        notebookOpen = true;
        readNoteText.SetActive(false);
        notebookPanel.SetActive(true);
        if (pageAudioSource != null && pageOpenSound != null)
            pageAudioSource.PlayOneShot(pageOpenSound);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    void CloseNotebook()
    {
        notebookOpen = false;
        notebookPanel.SetActive(false);
        if (pageAudioSource != null && pageCloseSound != null)
            pageAudioSource.PlayOneShot(pageCloseSound);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}