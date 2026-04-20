using UnityEngine;
using UnityEngine.EventSystems;

public class DropZone : MonoBehaviour, IDropHandler
{
    public string zoneType;
    public AudioSource correctSound;
    public AudioSource wrongSound;
    public void OnDrop(PointerEventData eventData)
    {
        DragItem item = eventData.pointerDrag.GetComponent<DragItem>();

        if (item != null)
        {
            if (item.itemType == zoneType)
            {
                Debug.Log("Correct!");
                correctSound.Play();
                // Set parent
                item.transform.SetParent(transform);

                // Convert screen position ? local position inside box
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    transform as RectTransform,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPoint
                );

                item.GetComponent<RectTransform>().localPosition = localPoint;

                item.LockItem();
                // Notify game manager
                GameManager.instance.ItemPlaced();
            }
            else
            {
                Debug.Log("Wrong!");
                wrongSound.Play();
                item.ResetPosition();
            }
        }
    }
}