using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int totalItems = 6;
    private int placedItems = 0;
    public AudioSource winSound;
    public GameObject winPopup;

    void Awake()
    {
        instance = this;
    }

    public void ItemPlaced()
    {
        placedItems++;

        if (placedItems >= totalItems)
        {
            winPopup.SetActive(true);
            winSound.Play();
        }
    }
}