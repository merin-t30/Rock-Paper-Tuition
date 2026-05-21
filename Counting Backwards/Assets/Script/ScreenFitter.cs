using UnityEngine;

public class ScreenFitter : MonoBehaviour
{
    [Header("Invisible Walls")]
    public Transform leftWall;
    public Transform rightWall;
    public Transform topWall;
    public Transform bottomWall;

    [Header("Wall Settings")]
    [Tooltip("Type the thickness of your walls here so we can push them off-screen!")]
    public float wallThickness = 2f;

    void Start()
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic) return;

        float screenHalfHeight = cam.orthographicSize;
        float screenHalfWidth = screenHalfHeight * cam.aspect;

        // Calculate exactly how far to push the walls so their inner edge touches the screen edge
        float horizontalOffset = screenHalfWidth + (wallThickness / 2f);
        float verticalOffset = screenHalfHeight + (wallThickness / 2f);

        // Snap the walls JUST outside the edges!
        if (leftWall != null) leftWall.position = new Vector3(cam.transform.position.x - horizontalOffset, cam.transform.position.y, 0f);
        if (rightWall != null) rightWall.position = new Vector3(cam.transform.position.x + horizontalOffset, cam.transform.position.y, 0f);
        if (topWall != null) topWall.position = new Vector3(cam.transform.position.x, cam.transform.position.y + verticalOffset, 0f);
        if (bottomWall != null) bottomWall.position = new Vector3(cam.transform.position.x, cam.transform.position.y - verticalOffset, 0f);
    }
}