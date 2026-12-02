using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HorrorEventController : MonoBehaviour
{
    [Header("Story UI")]
    public GameObject storyPanel;
    public TMP_Text storyText;
    [TextArea(3, 6)]
    public string[] storyLines;
    public float timePerLine = 3f;

    [Header("Jumpscare UI & Audio")]
    public GameObject jumpscareObject;
    public AudioSource audioSource;
    public AudioClip jumpscareSound;
    public float jumpscareDuration = 1.2f;

    private int currentLineIndex = 0;

    void Start()
    {
        if (storyPanel != null) storyPanel.SetActive(false);
        if (jumpscareObject != null) jumpscareObject.SetActive(false);
    }

    public void ShowStory()
    {
        if (storyPanel == null || storyLines.Length == 0) return;

        currentLineIndex = 0;
        storyPanel.SetActive(true);
        StopCoroutine(nameof(PlayStorySequence));
        StartCoroutine(nameof(PlayStorySequence));
    }

    private IEnumerator PlayStorySequence()
    {
        while (currentLineIndex < storyLines.Length)
        {
            storyText.text = storyLines[currentLineIndex];
            yield return new WaitForSeconds(timePerLine);
            currentLineIndex++;
        }

        storyPanel.SetActive(false);
    }

    public void TriggerJumpscare()
    {
        TriggerJumpscare(null, null);
    }

    public void TriggerJumpscare(Sprite overrideSprite, AudioClip overrideSound)
    {
        if (jumpscareObject == null) return;

        StopCoroutine(nameof(JumpscareRoutine));
        StartCoroutine(JumpscareRoutine(overrideSprite, overrideSound));
    }

    private IEnumerator JumpscareRoutine(Sprite overrideSprite, AudioClip overrideSound)
    {
        if (overrideSprite != null)
        {
            Image img = jumpscareObject.GetComponent<Image>();
            if (img != null) img.sprite = overrideSprite;
        }

        jumpscareObject.SetActive(true);

        AudioClip clipToPlay = overrideSound != null ? overrideSound : jumpscareSound;
        if (audioSource != null && clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }

        yield return new WaitForSeconds(jumpscareDuration);

        jumpscareObject.SetActive(false);
    }
}