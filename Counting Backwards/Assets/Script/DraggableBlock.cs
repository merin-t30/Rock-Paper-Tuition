using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class DraggableBlock : MonoBehaviour
{
    [Header("Block Settings")]
    public int blockValue;

    [Header("Movement Settings")]
    public float returnSpeed = 5f;
    public float hoverMultiplier = 1.15f;

    [Header("Shelf Boundaries (Math Lock)")]
    [Tooltip("The furthest LEFT the block can go")]
    public float minX = -5f;
    [Tooltip("The furthest RIGHT the block can go")]
    public float maxX = 5f;
    [Tooltip("The exact Y height of the shelf surface")]
    public float lockedY = -1.5f;

    private Vector3 startPosition;
    private Vector3 originalScale;
    private int originalSortingOrder;

    private bool isDragging = false;
    public bool isPlaced = false;
    private bool overShelf = false;

    private Collider2D col;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        originalScale = transform.localScale;

        col = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null) originalSortingOrder = spriteRenderer.sortingOrder;

        rb.gravityScale = 0f;

        // We only freeze rotation now. We let our math handle the X and Y positions!
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (isPlaced) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            touchPosition.z = 0;

            if (col == Physics2D.OverlapPoint(touchPosition))
            {
                isDragging = true;
                GameManager.Instance.FadeInstructionText();
                StopAllCoroutines();

                transform.localScale = originalScale * hoverMultiplier;
                if (spriteRenderer != null) spriteRenderer.sortingOrder = 100;
            }
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            transform.localScale = originalScale;
            if (spriteRenderer != null) spriteRenderer.sortingOrder = originalSortingOrder;

            DropBlock();
        }
    }

    void FixedUpdate()
    {
        if (isDragging)
        {
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            touchPosition.z = 0;
            rb.MovePosition(Vector3.Lerp(transform.position, touchPosition, 15f * Time.fixedDeltaTime));
        }
    }

    // This runs AFTER all physics calculations, forcing the block to obey our math
    void LateUpdate()
    {
        if (isPlaced)
        {
            Vector3 clampedPosition = transform.position;

            // Force the X position to stay strictly between minX and maxX
            clampedPosition.x = Mathf.Clamp(clampedPosition.x, minX, maxX);

            // Force the Y position to stay exactly on the shelf
            clampedPosition.y = lockedY;

            // Apply the locked coordinates
            transform.position = clampedPosition;

            // Kill any leftover physics bouncing/sliding
            rb.linearVelocity = Vector2.zero;
        }
    }

    void DropBlock()
    {
        if (overShelf && GameManager.Instance.CheckPlacement(blockValue))
        {
            isPlaced = true;
            Transform targetSlot = GameManager.Instance.GetNextSnapPoint();

            if (targetSlot != null)
            {
                StartCoroutine(SnapToSlot(targetSlot.position));
            }
        }
        else
        {
            StartCoroutine(GlideBackToStart());
        }
    }

    IEnumerator SnapToSlot(Vector3 targetPos)
    {
        col.enabled = false;
        float progress = 0;
        Vector3 currentPos = transform.position;

        while (progress < 1)
        {
            transform.position = Vector3.Lerp(currentPos, targetPos, progress);
            progress += Time.deltaTime * 8f;
            yield return null;
        }

        transform.position = targetPos;
        col.enabled = true;
    }

    IEnumerator GlideBackToStart()
    {
        col.enabled = false;
        float progress = 0;
        Vector3 currentPos = transform.position;

        while (progress < 1)
        {
            transform.position = Vector3.Lerp(currentPos, startPosition, progress);
            progress += Time.deltaTime * returnSpeed;
            yield return null;
        }

        transform.position = startPosition;
        col.enabled = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Shelf")) overShelf = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Shelf")) overShelf = false;
    }
}