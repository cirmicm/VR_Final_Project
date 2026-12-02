using UnityEngine;

public class JumpscareOnTouch : MonoBehaviour
{
    [Header("Trigger Settings")]
    public string playerTag = "Player";
    public bool use2DPhysics = false;
    public bool triggerOnce = true;
    public bool hideItemAfterTrigger = true;

    [Header("Event Controller (Optional)")]
    public HorrorEventController eventController;

    [Header("Optional Specific Jumpscare")]
    public Sprite specificJumpscareSprite;
    public AudioClip specificJumpscareSound;

    private bool hasTriggered = false;

    void Start()
    {
        if (eventController == null)
        {
            eventController = FindAnyObjectByType<HorrorEventController>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (use2DPhysics) return;
        HandleTouch(other.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!use2DPhysics) return;
        HandleTouch(other.gameObject);
    }

    private void HandleTouch(GameObject touchingObject)
    {
        if (triggerOnce && hasTriggered) return;
        if (!touchingObject.CompareTag(playerTag)) return;

        hasTriggered = true;

        if (eventController != null)
        {
            if (specificJumpscareSprite != null || specificJumpscareSound != null)
            {
                eventController.TriggerJumpscare(specificJumpscareSprite, specificJumpscareSound);
            }
            else
            {
                eventController.TriggerJumpscare();
            }
        }
        else
        {
            Debug.LogWarning("HorrorEventController not found in scene.");
        }

        if (hideItemAfterTrigger)
        {
            gameObject.SetActive(false);
        }
    }
}