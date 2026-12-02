using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ExitInteractable : MonoBehaviour
{
    [Header("Next Level Settings")]
    [Tooltip("Exact name of the next scene added in Build Profiles > Scene List")]
    public string nextSceneName = "Level2";
    public bool loadByBuildIndexInstead = false;

    [Header("Interaction Mode")]
    public string playerTag = "Player";
    public bool interactOnTouch = false;
    public KeyCode keyboardInteractKey = KeyCode.E;
    public string controllerInteractButton = "Submit"; // Maps to A / Cross by default in Input Manager

    [Header("Optional Prompt UI")]
    public TMP_Text promptText;
    public string lockedMessage = "Collect all items first!";
    public string readyMessage = "Press E / A to Enter Next Level";

    [Header("References")]
    public MissionTracker missionTracker;

    private bool playerInRange = false;
    private bool isTransitioning = false;

    void Start()
    {
        if (missionTracker == null)
        {
            missionTracker = FindAnyObjectByType<MissionTracker>();
        }

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isTransitioning || !playerInRange || interactOnTouch) return;

        UpdatePrompt();

        bool pressedInteract = Input.GetKeyDown(keyboardInteractKey) || SafeGetButtonDown(controllerInteractButton);
        if (pressedInteract)
        {
            TryAdvanceLevel();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInRange = true;

        if (interactOnTouch)
        {
            TryAdvanceLevel();
        }
        else
        {
            UpdatePrompt();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInRange = false;
        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }

    private void UpdatePrompt()
    {
        if (promptText == null) return;

        bool canExit = missionTracker != null && missionTracker.IsMissionComplete;
        promptText.gameObject.SetActive(true);
        promptText.text = canExit ? readyMessage : lockedMessage;
    }

    public void TryAdvanceLevel()
    {
        if (isTransitioning) return;

        if (missionTracker == null || !missionTracker.IsMissionComplete)
        {
            UpdatePrompt();
            return;
        }

        isTransitioning = true;

        // Unlock cursor before loading the next scene if needed
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (loadByBuildIndexInstead)
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextIndex);
            }
            else
            {
                Debug.LogWarning("No next scene index found in Build Profiles > Scene List.");
            }
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private bool SafeGetButtonDown(string buttonName)
    {
        if (string.IsNullOrEmpty(buttonName)) return false;
        try
        {
            return Input.GetButtonDown(buttonName);
        }
        catch
        {
            return false;
        }
    }
}