using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI questionTextUI;
    public Image questionGraphicUI;
    public GameObject yesButton;
    public GameObject noButton;
    public TextMeshProUGUI finalScoreTextUI; // NEW: The dedicated score text box

    [Header("Game Data")]
    public QuestionData[] questions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Start()
    {
        // Ensure the final score screen is hidden at the start
        finalScoreTextUI.gameObject.SetActive(false);
        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        if (currentQuestionIndex < questions.Length)
        {
            questionTextUI.text = questions[currentQuestionIndex].questionText;
            questionGraphicUI.sprite = questions[currentQuestionIndex].questionImage;
        }
        else
        {
            // The quiz is over! Hide all the normal game elements
            questionGraphicUI.gameObject.SetActive(false);
            questionTextUI.gameObject.SetActive(false); // Hide the question text
            yesButton.SetActive(false);
            noButton.SetActive(false);

            // Turn ON our new centered score text box
            finalScoreTextUI.gameObject.SetActive(true);

            // Choose a message based on the score
            string finalMessage = "";
            if (score == 9)
            {
                finalMessage = "Perfect!\nYou are a superstar!";
            }
            else if (score >= 6)
            {
                finalMessage = "Great job!\nWell done!";
            }
            else
            {
                finalMessage = "Good try!\nKeep learning!";
            }

            // Use Rich Text tags (<b> for bold, <size> for big numbers)
            finalScoreTextUI.text = "<b>" + finalMessage + "</b>\n\n<size=150%><b>" + score + " / 9</b></size>";
        }
    }

    public void UserSelectedYes()
    {
        CheckAnswer(true);
    }

    public void UserSelectedNo()
    {
        CheckAnswer(false);
    }

    void CheckAnswer(bool userChoice)
    {
        if (userChoice == questions[currentQuestionIndex].isTrue)
        {
            score++;
        }

        currentQuestionIndex++;
        DisplayQuestion();
    }
}