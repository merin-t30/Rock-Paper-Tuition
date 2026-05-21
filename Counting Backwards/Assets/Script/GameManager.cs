using UnityEngine;
using TMPro; // <-- NEW: We need this to talk to TextMeshPro!

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int expectedNumber = 9;

    [Header("Snap Slots")]
    public Transform[] snapPoints;
    private int currentSlotIndex = 0;

    [Header("Instructions")]
    public TextMeshPro instructionText; // <-- NEW: Holds your text object
    private bool hasFaded = false;      // <-- NEW: Makes sure it only fades once

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public bool CheckPlacement(int placedNumber)
    {
        if (placedNumber == expectedNumber)
        {
            expectedNumber--;
            return true;
        }
        return false;
    }

    public Transform GetNextSnapPoint()
    {
        if (currentSlotIndex < snapPoints.Length)
        {
            Transform point = snapPoints[currentSlotIndex];
            currentSlotIndex++;
            return point;
        }
        return null;
    }

    // --- NEW: Function to fade the text and push it back ---
    public void FadeInstructionText()
    {
        // If we already faded it, or if we forgot to plug in the text, do nothing!
        if (hasFaded || instructionText == null) return;

        // 1. Make it slightly transparent (Change the Alpha)
        Color newColor = instructionText.color;
        newColor.a = 0.5f; // 0.3f means 30% visibility. You can tweak this!
        instructionText.color = newColor;

        // 2. Push it to the background so blocks glide OVER it
        instructionText.sortingOrder = -10;

        // 3. Mark it as done
        hasFaded = true;
    }
}