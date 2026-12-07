using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Item Info")]
    public string itemName = "Rusty Key";
    public string playerTag = "Player";
    public bool use2DPhysics = false;
    public bool hideOnCollect = true;

    [Header("Optional Links")]
    public MissionTracker missionTracker;
    public Elevator_Item_Unlock elevatorItemUnlock;
    public JumpscareOnTouch optionalJumpscare;

    private bool collected = false;

    void Start()
    {
        if (missionTracker == null)
        {
            missionTracker = FindAnyObjectByType<MissionTracker>();
        }

        if (elevatorItemUnlock == null)
        {
            elevatorItemUnlock = FindAnyObjectByType<Elevator_Item_Unlock>();
        }

        if (optionalJumpscare == null)
        {
            optionalJumpscare = GetComponent<JumpscareOnTouch>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (use2DPhysics) return;
        TryCollect(other.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!use2DPhysics) return;
        TryCollect(other.gameObject);
    }

    private void TryCollect(GameObject touchingObject)
    {
        if (collected) return;
        if (!touchingObject.CompareTag(playerTag)) return;

        collected = true;

        if (missionTracker != null)
        {
            missionTracker.CollectItem(itemName);
        }

        if (elevatorItemUnlock != null)
        {
            elevatorItemUnlock.AddItem(1);
        }
        else
        {
            Debug.LogWarning("Elevator_Item_Unlock not found in scene.");
        }

        if (optionalJumpscare != null)
        {
            // JumpscareOnTouch handles its own trigger logic when touched
        }

        if (hideOnCollect)
        {
            gameObject.SetActive(false);
        }
    }
}