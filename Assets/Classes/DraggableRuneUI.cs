using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class DraggableRuneUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Rune runeData;
    [HideInInspector] public Transform originalParent;
    [HideInInspector] public int sourceSlotIndex = -1; // -1 means it came from the unequipped inventory pool
    [HideInInspector] public RuneMenuManager menuManager;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Canvas rootCanvas;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;

        // Move to top of Canvas hierarchy so it renders above all other slots while dragging
        transform.SetParent(rootCanvas.transform);
        transform.SetAsLastSibling();

        // Allow raycasts to pass through the dragged card so the slot underneath detects OnDrop
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1.0f;

        // If it wasn't dropped onto a valid slot, snap back to where it started
        if (transform.parent == rootCanvas.transform)
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = Vector2.zero;
        }
    }
}
