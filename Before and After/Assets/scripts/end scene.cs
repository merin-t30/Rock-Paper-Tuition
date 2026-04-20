using UnityEngine;
using System.Collections;

public class Endscene : MonoBehaviour
{
    public GameObject congrats;
    public GameObject wrongicon;

    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;

    public void CorrectAnswer()
    {
        congrats.SetActive(true);
        audioSource.PlayOneShot(correctSound);
    }

    public void WrongAnswer()
    {
        audioSource.PlayOneShot(wrongSound);
        StartCoroutine(ShowWrongicon());
    }

    IEnumerator ShowWrongicon()
    {
        wrongicon.SetActive(true);
        yield return new WaitForSeconds(2f);
        wrongicon.SetActive(false);
    }
}