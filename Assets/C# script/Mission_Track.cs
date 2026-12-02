using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

public class MissionTracker : MonoBehaviour
{
    [Header("Mission UI")]
    public TMP_Text missionText;
    public string missionTitle = "Collect 3 Items";
    public int targetItemCount = 3;

    [Header("Collection Rules")]
    [Tooltip("Keep false so collecting 3 copies of the same item counts as 3.")]
    public bool requireUniqueItemNames = false;

    [Header("Collected Items")]
    public int totalCollectedCount = 0;
    public List<string> collectedItems = new List<string>();

    void Start()
    {
        RefreshUI();
    }

    public void CollectItem(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName)) return;

        if (requireUniqueItemNames && collectedItems.Contains(itemName))
        {
            RefreshUI();
            return;
        }

        collectedItems.Add(itemName);
        totalCollectedCount++;
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (missionText == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"<b>{missionTitle}</b>");

        if (targetItemCount > 0)
        {
            sb.AppendLine($"Collected: {totalCollectedCount}/{targetItemCount}");
        }
        else
        {
            sb.AppendLine($"Collected: {totalCollectedCount}");
        }

        if (collectedItems.Count == 0)
        {
            sb.Append("• None yet");
        }
        else
        {
            // Preserve first-seen order while counting duplicates
            List<string> uniqueOrder = new List<string>();
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (string item in collectedItems)
            {
                if (!counts.ContainsKey(item))
                {
                    uniqueOrder.Add(item);
                    counts[item] = 0;
                }
                counts[item]++;
            }

            for (int i = 0; i < uniqueOrder.Count; i++)
            {
                string name = uniqueOrder[i];
                int qty = counts[name];

                if (qty > 1)
                {
                    sb.Append($"• {name} x{qty}");
                }
                else
                {
                    sb.Append($"• {name}");
                }

                if (i < uniqueOrder.Count - 1)
                {
                    sb.AppendLine();
                }
            }
        }

        missionText.text = sb.ToString();

        if (IsMissionComplete)
        {
            sb.AppendLine("<color=#7CFC00>Objective Complete! Reach the exit.</color>");
        }
    }
    public bool IsMissionComplete
    {
        get
        {
            return targetItemCount > 0 && totalCollectedCount >= targetItemCount;
        }
    }
}

