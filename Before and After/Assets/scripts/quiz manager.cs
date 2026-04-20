using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class QuizManager : MonoBehaviour
{
    public GameObject correct;
    public GameObject wrong;

    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public void CorrectAnswer()
    {
        StartCoroutine(ShowCorrect());
        audioSource.PlayOneShot(correctSound);
    }

    public void WrongAnswer()
    {
        audioSource.PlayOneShot(wrongSound);
        StartCoroutine(ShowWrong());
    }

    IEnumerator ShowCorrect()
    {
        correct.SetActive(true);
        yield return new WaitForSeconds(2f);

        correct.SetActive(false);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }

    IEnumerator ShowWrong()
    {
        wrong.SetActive(true);
        yield return new WaitForSeconds(2f);

        wrong.SetActive(false);
    }
}