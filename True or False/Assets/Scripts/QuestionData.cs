using UnityEngine;

// This tag makes sure we can edit these variables directly inside the Unity Inspector
[System.Serializable]
public class QuestionData
{
    // The text of the question (e.g., "Does a cow give us milk?")
    public string questionText;

    // The visual aid sprite (e.g., the cow image)
    public Sprite questionImage;

    // Is the correct answer YES (true) or NO (false)?
    public bool isTrue;
}