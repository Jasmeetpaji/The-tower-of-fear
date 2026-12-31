using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ElevatorSystem : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour playerController;
    [Header("Elevator Interior")]
    public Transform elevatorInsidePosition;
    [Header("Floor Walk-Out Positions")]
    [Tooltip("Assign one outside-elevator position for each floor.")]
    public Transform[] floorWalkOutPositions = new Transform[10];
    [Header("UI")]
    public GameObject elevatorPrompt;
    public GameObject elevatorPanel;
    public CanvasGroup blackScreen;
    public TMP_Text warningText;
    [Header("Floor Buttons")]
    public Button[] floorButtons = new Button[10];
    [Header("Fade Settings")]
    public float fadeDuration = 1.5f;
    public float warningDuration = 2.5f;
    private bool playerNearby;
    private bool insideElevator;
    private bool isTransitioning;
    private int nextFloorIndex = 0;
    private Coroutine warningCoroutine;
    void Start()
    {
        elevatorPrompt.SetActive(false);
        elevatorPanel.SetActive(false);
        warningText.gameObject.SetActive(false);
        blackScreen.alpha = 0f;
        blackScreen.gameObject.SetActive(false);
        for (int i = 0; i < floorButtons.Length; i++)
        {
            int floor = i;
            if (floorButtons[i] != null)
            {
                floorButtons[i].onClick.AddListener(
                    () => SelectFloor(floor)
                );
            }
        }
    }
    void Update()
    {
        if (playerNearby && !insideElevator &&
            !isTransitioning && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(EnterElevator());
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !insideElevator)
        {
            playerNearby = true;
            elevatorPrompt.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            elevatorPrompt.SetActive(false);
        }
    }
    IEnumerator EnterElevator()
    {
        isTransitioning = true;
        elevatorPrompt.SetActive(false);
        if (playerController != null)
            playerController.enabled = false;
        yield return StartCoroutine(FadeToBlack());
        player.position = elevatorInsidePosition.position;
        player.rotation = elevatorInsidePosition.rotation;
        elevatorPanel.SetActive(true);
        yield return StartCoroutine(FadeFromBlack());
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        insideElevator = true;
        isTransitioning = false;
    }
    public void SelectFloor(int floorIndex)
    {
        if (isTransitioning || !insideElevator)
            return;
        if (floorIndex != nextFloorIndex)
        {
            ShowWarning();
            return;
        }
        if (floorIndex < 0 ||
            floorIndex >= floorWalkOutPositions.Length)
            return;
        if (floorWalkOutPositions[floorIndex] == null)
        {
            Debug.LogWarning(
                "Walk-out position for Floor " +
                (floorIndex + 1) + " is missing!"
            );
            return;
        }
        StartCoroutine(TravelToFloor(floorIndex));
    }
    IEnumerator TravelToFloor(int floorIndex)
    {
        isTransitioning = true;
        elevatorPanel.SetActive(false);
        warningText.gameObject.SetActive(false);
        yield return StartCoroutine(FadeToBlack());
        Transform destination = floorWalkOutPositions[floorIndex];
        player.position = destination.position;
        player.rotation = destination.rotation;
        nextFloorIndex++;
        yield return StartCoroutine(FadeFromBlack());
        insideElevator = false;
        isTransitioning = false;
        if (playerController != null)
            playerController.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void ShowWarning()
    {
        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);
        warningCoroutine = StartCoroutine(WarningMessage());
    }
    IEnumerator WarningMessage()
    {
        warningText.text = "Explore each floor before proceeding.";
        warningText.gameObject.SetActive(true);
        yield return new WaitForSeconds(warningDuration);
        warningText.gameObject.SetActive(false);
        warningCoroutine = null;
    }
    IEnumerator FadeToBlack()
    {
        blackScreen.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            blackScreen.alpha =
                Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }
        blackScreen.alpha = 1f;
    }
    IEnumerator FadeFromBlack()
    {
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            blackScreen.alpha =
                1f - Mathf.Clamp01(timer / fadeDuration);
            yield return null;
        }
        blackScreen.alpha = 0f;
        blackScreen.gameObject.SetActive(false);
    }
}