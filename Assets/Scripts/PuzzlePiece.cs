using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class PuzzlePiece : MonoBehaviour
{
    [Header("Snap Settings")]
    public float snapDistance = 0.75f;
    public int normalSortingOrder = 2;
    public int dragSortingOrder = 20;

    private SpriteRenderer spriteRenderer;
    private PuzzleManager manager;
    private Vector2 correctPosition;
    private int pieceId;
    private bool isDragging = false;
    private Vector3 dragOffset;
    private Camera mainCam;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCam = Camera.main;
        spriteRenderer.sortingOrder = normalSortingOrder;
    }

    public void Init(Sprite sprite, Vector2 targetPos, PuzzleManager owner, int id)
    {
        pieceId = id;
        manager = owner;
        correctPosition = targetPos;
        spriteRenderer.sprite = sprite;
        name = $"Piece_{pieceId}";
    }

    private void OnMouseDown()
    {
        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        isDragging = true;
        spriteRenderer.sortingOrder = dragSortingOrder;

        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;
        dragOffset = transform.position - mouseWorld;
    }

    private void OnMouseDrag()
    {
        if (!isDragging || mainCam == null) return;

        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;
        transform.position = mouseWorld + dragOffset;
    }

    private void OnMouseUp()
    {
        if (!isDragging) return;

        isDragging = false;
        spriteRenderer.sortingOrder = normalSortingOrder;

        if (manager != null)
        {
            Vector2 nearest = manager.GetNearestSlotPosition(transform.position, snapDistance, out bool snapped);
            if (snapped)
            {
                transform.position = new Vector3(nearest.x, nearest.y, transform.position.z);
            }
            manager.OnPieceDropped();
        }
    }

    public bool IsAtCorrectSlot(float tolerance)
    {
        return Vector2.Distance(transform.position, correctPosition) <= tolerance;
    }
}