using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class GameManager : MonoBehaviour
{
    [Header("UI Containers")]
    public Transform platesContainer;
    public Transform buttonsContainer;
    public TextMeshProUGUI questionText;

    [Header("Prefabs & Sprites")]
    public GameObject platePrefab;
    public GameObject answerButtonPrefab;
    public Sprite cookieSprite;
    public Sprite bananaSprite;

    [Header("Feedback Colors")]
    public Color normalColor = Color.white;
    public Color correctColor = new Color(0.2f, 0.8f, 0.2f); // Bright Green
    public Color wrongColor = new Color(0.9f, 0.2f, 0.2f);   // Bright Red

    private int correctAnswer;
    private bool isAnswering = false; // Prevents kids from spam-clicking buttons

    void Start()
    {
        GenerateLevel();
    }

    public void GenerateLevel()
    {
        isAnswering = false; // Unlock the buttons for the new round

        // 1. Clear the old level
        foreach (Transform child in platesContainer) Destroy(child.gameObject);
        foreach (Transform child in buttonsContainer) Destroy(child.gameObject);

        // 2. Set up the math logic
        int totalPlates = 5;
        correctAnswer = Random.Range(1, 5);
        questionText.text = "How many plates of   <voffset=0.24em><sprite=0></voffset>are there?"; 

        // 3. Shuffle plates
        List<bool> platesData = new List<bool>();
        for (int i = 0; i < correctAnswer; i++) platesData.Add(true);
        for (int i = 0; i < (totalPlates - correctAnswer); i++) platesData.Add(false);
        platesData = platesData.OrderBy(x => Random.value).ToList();

        // 4. Spawn Plates
        foreach (bool isCookie in platesData)
        {
            GameObject newPlate = Instantiate(platePrefab, platesContainer);
            Image[] itemImages = newPlate.GetComponentsInChildren<Image>();
            for (int i = 1; i < itemImages.Length; i++)
            {
                itemImages[i].sprite = isCookie ? cookieSprite : bananaSprite;
            }
        }

        // 5. Shuffle Buttons
        List<int> buttonAnswers = new List<int> { correctAnswer };
        while (buttonAnswers.Count < 3)
        {
            int wrongAnswer = Random.Range(1, 6);
            if (!buttonAnswers.Contains(wrongAnswer)) buttonAnswers.Add(wrongAnswer);
        }
        buttonAnswers = buttonAnswers.OrderBy(x => Random.value).ToList();

        // 6. Spawn Buttons
        foreach (int answer in buttonAnswers)
        {
            GameObject newButton = Instantiate(answerButtonPrefab, buttonsContainer);
            newButton.GetComponentInChildren<TextMeshProUGUI>().text = answer.ToString();

            // Grab the image component so we can change its color when clicked
            Image buttonImage = newButton.GetComponent<Image>();
            buttonImage.color = normalColor;

            int savedAnswer = answer;
            newButton.GetComponent<Button>().onClick.AddListener(() => CheckAnswer(savedAnswer, buttonImage));
        }
    }

    // --- NEW INTERACTIVITY LOGIC ---

    public void CheckAnswer(int selectedNumber, Image clickedButtonImage)
    {
        if (isAnswering) return; // If we are already loading a level, ignore extra clicks
        isAnswering = true;

        if (selectedNumber == correctAnswer)
        {
            clickedButtonImage.color = correctColor; // Turn green!
            StartCoroutine(NextLevelRoutine());
        }
        else
        {
            clickedButtonImage.color = wrongColor; // Turn red!
            StartCoroutine(ResetWrongButton(clickedButtonImage));
        }
    }

    IEnumerator NextLevelRoutine()
    {
        // Pause for 1.5 seconds so the child can celebrate seeing the green button
        yield return new WaitForSeconds(1.5f);
        GenerateLevel(); // Start a brand new round!
    }

    IEnumerator ResetWrongButton(Image buttonImage)
    {
        // Pause for half a second, then turn it back to normal and let them try again
        yield return new WaitForSeconds(0.5f);
        buttonImage.color = normalColor;
        isAnswering = false;
    }
}