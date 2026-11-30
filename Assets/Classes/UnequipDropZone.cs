using UnityEngine;
using UnityEngine.EventSystems;

public class UnequipDropZone : MonoBehaviour, IDropHandler
{
    public RuneMenuManager menuManager;

    public void OnDrop(PointerEventData eventData)
    {
        DraggableRuneUI draggedRune = eventData.pointerDrag?.GetComponent<DraggableRuneUI>();
        if (draggedRune == null) return;

        // Only process if the rune was dragged OUT of one of the 8 mod slots (index 0-7)
        if (draggedRune.sourceSlotIndex != -1)
        {
            if (menuManager.isEditingPlayer)
            {
                Player.Instance.UnequipRuneAtSlot(draggedRune.sourceSlotIndex);
            }
            else if (Player.Instance.GetEquippedWeapon() != null)
            {
                Player.Instance.GetEquippedWeapon().UnequipRuneAtSlot(draggedRune.sourceSlotIndex);
            }

            // Refresh UI to snap the card cleanly back into the pool and update live stats
            menuManager.RefreshUI();
        }
    }
}
