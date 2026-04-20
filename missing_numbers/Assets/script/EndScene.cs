using System.Xml;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScene : MonoBehaviour
{
    [Header("UI Feedback Panels")]
    public GameObject congrats;
    public GameObject failPanel;

    [Header("Wrong Buttons")]
    public Button[] wrongButtons;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;

    // 1. Link this to the CORRECT button's OnClick event
    public void OnCorrectAnswer()
    {
        congrats.SetActive(true);
        failPanel.SetActive(false); // Ensure fail panel is hidden
        audioSource.PlayOneShot(correctSound);
        foreach (Button btn in wrongButtons)
        {
            btn.interactable = false;

            ColorBlock cb = btn.colors;
            cb.disabledColor = cb.normalColor;   // Keep same color
            btn.colors = cb;
        }
    }

    // 2. Link this to all WRONG buttons' OnClick events
    public void OnWrongAnswer()
    {
        failPanel.SetActive(true);
        audioSource.PlayOneShot(wrongSound);

        // Hide the "Try Again" message after 1.5 seconds
        Invoke("HideFailPanel", 1.5f);
    }

    private void HideFailPanel()
    {

        failPanel.SetActive(false);
    }
}