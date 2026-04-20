using System.Xml;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    [Header("UI Feedback Panels")]
    public GameObject successPanel;
    public GameObject failPanel;
   

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;

    // 1. Link this to the CORRECT button's OnClick event
    public void OnCorrectAnswer()
    {
        successPanel.SetActive(true);
        failPanel.SetActive(false); // Ensure fail panel is hidden
        audioSource.PlayOneShot(correctSound);

        // Wait 2 seconds, then load the next scene in the build order
        Invoke("LoadNextScene", 2.0f);
    }

    // 2. Link this to all WRONG buttons' OnClick events
    public void OnWrongAnswer()
    {
        failPanel.SetActive(true);
        audioSource.PlayOneShot(wrongSound);

        // Hide the "Try Again" message after 1.5 seconds
        Invoke("HideFailPanel", 1.5f);
    }

    private void HideFailPanel() => failPanel.SetActive(false);

    private void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // If it's the last level, restart or go to menu
            SceneManager.LoadScene(0);
        }
    }
}