using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class ToolbarSlot
{
    public string itemId;
    public string itemName;
    public Sprite icon;
    public int count;
    public int maxStack = 99;
    public bool isMissionItem; // Keep false for toolbar-only specific items
}

[Serializable]
public class ToolbarSlotUI
{
    public Button slotButton;
    public Image iconImage;
    public TMP_Text labelText;
    public GameObject selectedHighlight;
}

public class ToolbarController : MonoBehaviour
{
    [Header("Toolbar Slots")]
    public int slotCount = 4;
    public List<ToolbarSlot> slots = new List<ToolbarSlot>();
    public List<ToolbarSlotUI> slotUIs = new List<ToolbarSlotUI>();

    [Header("Selection & Controls")]
    public int selectedIndex = 0;
    public bool allowScrollWheel = true;
    public string nextSlotButton = ""; // Optional Input Manager button name (e.g. "NextSlot")
    public string prevSlotButton = ""; // Optional Input Manager button name (e.g. "PrevSlot")

    public event Action<int, ToolbarSlot> OnSlotSelected;
    public event Action<int, ToolbarSlot> OnItemUsed;

    void Awake()
    {
        EnsureSlotCount();
        HookUpSlotButtons();
    }

    void Start()
    {
        SelectSlot(Mathf.Clamp(selectedIndex, 0, slotCount - 1));
        RefreshAllUI();
    }

    void Update()
    {
        HandleNumberHotkeys();

        if (allowScrollWheel)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0.05f) SelectPreviousSlot();
            else if (scroll < -0.05f) SelectNextSlot();
        }

        if (!string.IsNullOrEmpty(nextSlotButton) && Input.GetButtonDown(nextSlotButton))
        {
            SelectNextSlot();
        }

        if (!string.IsNullOrEmpty(prevSlotButton) && Input.GetButtonDown(prevSlotButton))
        {
            SelectPreviousSlot();
        }
    }

    private void EnsureSlotCount()
    {
        if (slotCount < 1) slotCount = 1;
        while (slots.Count < slotCount)
        {
            slots.Add(new ToolbarSlot());
        }
    }

    private void HookUpSlotButtons()
    {
        for (int i = 0; i < slotUIs.Count; i++)
        {
            int index = i;
            if (slotUIs[i].slotButton != null)
            {
                slotUIs[i].slotButton.onClick.RemoveAllListeners();
                slotUIs[i].slotButton.onClick.AddListener(() => SelectSlot(index));
            }
        }
    }

    private void HandleNumberHotkeys()
    {
        int maxKeys = Mathf.Min(slotCount, 9);
        for (int i = 0; i < maxKeys; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);
            }
        }
    }

    public void SelectNextSlot()
    {
        SelectSlot((selectedIndex + 1) % slotCount);
    }

    public void SelectPreviousSlot()
    {
        SelectSlot((selectedIndex - 1 + slotCount) % slotCount);
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slotCount) return;

        selectedIndex = index;
        RefreshSelectionVisuals();
        OnSlotSelected?.Invoke(selectedIndex, slots[selectedIndex]);
    }

    // Only places specific toolbar items (rejects mission items)
    public bool TryAddSpecificItem(string itemId, string itemName, Sprite icon, int amount = 1, int maxStack = 99, bool isMissionItem = false)
    {
        if (isMissionItem)
        {
            Debug.Log($"Item '{itemName}' is a mission item and belongs in the mission bar, not the toolbar.");
            return false;
        }

        if (amount <= 0) return false;

        // 1. Stack into an existing slot with the same itemId if possible
        for (int i = 0; i < slotCount; i++)
        {
            ToolbarSlot slot = slots[i];
            if (!string.IsNullOrEmpty(slot.itemId) && slot.itemId == itemId && slot.count < slot.maxStack)
            {
                int spaceLeft = slot.maxStack - slot.count;
                int toAdd = Mathf.Min(spaceLeft, amount);
                slot.count += toAdd;
                amount -= toAdd;

                if (amount <= 0)
                {
                    RefreshAllUI();
                    return true;
                }
            }
        }

        // 2. Otherwise place into the first empty slot
        for (int i = 0; i < slotCount; i++)
        {
            ToolbarSlot slot = slots[i];
            if (string.IsNullOrEmpty(slot.itemId) || slot.count <= 0)
            {
                int toAdd = Mathf.Min(maxStack, amount);
                slot.itemId = itemId;
                slot.itemName = itemName;
                slot.icon = icon;
                slot.maxStack = maxStack;
                slot.count = toAdd;
                slot.isMissionItem = false;

                amount -= toAdd;
                RefreshAllUI();

                if (amount <= 0) return true;
            }
        }

        RefreshAllUI();
        return amount <= 0;
    }

    public void UseSelectedItem(bool consumeOne = false)
    {
        if (selectedIndex < 0 || selectedIndex >= slotCount) return;

        ToolbarSlot slot = slots[selectedIndex];
        if (string.IsNullOrEmpty(slot.itemId) || slot.count <= 0) return;

        OnItemUsed?.Invoke(selectedIndex, slot);

        if (consumeOne)
        {
            slot.count--;
            if (slot.count <= 0)
            {
                ClearSlot(selectedIndex);
            }
            else
            {
                RefreshSlotUI(selectedIndex);
            }
        }
    }

    public void ClearSlot(int index)
    {
        if (index < 0 || index >= slotCount) return;

        slots[index].itemId = "";
        slots[index].itemName = "";
        slots[index].icon = null;
        slots[index].count = 0;
        slots[index].isMissionItem = false;

        RefreshSlotUI(index);
    }

    public void RefreshAllUI()
    {
        for (int i = 0; i < slotUIs.Count; i++)
        {
            RefreshSlotUI(i);
        }
        RefreshSelectionVisuals();
    }

    private void RefreshSlotUI(int uiIndex)
    {
        if (uiIndex < 0 || uiIndex >= slotUIs.Count) return;

        ToolbarSlotUI ui = slotUIs[uiIndex];
        bool hasData = uiIndex < slots.Count && !string.IsNullOrEmpty(slots[uiIndex].itemId) && slots[uiIndex].count > 0;
        Sprite activeIcon = hasData ? slots[uiIndex].icon : null;
        bool showIcon = hasData && activeIcon != null;

        if (ui.iconImage != null)
        {
            ui.iconImage.sprite = activeIcon;
            ui.iconImage.enabled = showIcon;
        }

        if (ui.labelText != null)
        {
            if (!hasData)
            {
                ui.labelText.enabled = true;
                ui.labelText.text = $"{uiIndex + 1}";
            }
            else if (showIcon)
            {
                ui.labelText.enabled = slots[uiIndex].count > 1;
                ui.labelText.text = slots[uiIndex].count > 1 ? $"x{slots[uiIndex].count}" : "";
            }
            else
            {
                ui.labelText.enabled = true;
                ui.labelText.text = slots[uiIndex].count > 1
                    ? $"{slots[uiIndex].itemName} x{slots[uiIndex].count}"
                    : slots[uiIndex].itemName;
            }
        }
    }

    private void RefreshSelectionVisuals()
    {
        for (int i = 0; i < slotUIs.Count; i++)
        {
            if (slotUIs[i].selectedHighlight != null)
            {
                slotUIs[i].selectedHighlight.SetActive(i == selectedIndex);
            }
        }
    }
}