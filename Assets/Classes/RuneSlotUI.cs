using UnityEngine;
using UnityEngine.EventSystems;

public class RuneSlotUI : MonoBehaviour, IDropHandler
{
    public int slotIndex; // Set 0 through 7 in Inspector
    [HideInInspector] public bool isPlayerSlot;
    public RuneMenuManager menuManager;

    public void OnDrop(PointerEventData eventData)
    {
        DraggableRuneUI draggedRune = eventData.pointerDrag?.GetComponent<DraggableRuneUI>();
        if (draggedRune == null || draggedRune.runeData == null) return;

        if (draggedRune.runeData.IsAbilityRune != isPlayerSlot) return;

        bool equipSuccess = false;

        if (!isPlayerSlot)
        {
            Weapon activeWeapon = Player.Instance.GetEquippedWeapon();
            if (activeWeapon != null)
            {
                equipSuccess = activeWeapon.TryEquipRuneAtSlot(draggedRune.runeData, slotIndex);
                if (equipSuccess && draggedRune.sourceSlotIndex != -1 && draggedRune.sourceSlotIndex != slotIndex)
                {
                    activeWeapon.UnequipRuneAtSlot(draggedRune.sourceSlotIndex);
                }
            }
        }
        else
        {
            equipSuccess = Player.Instance.TryEquipRuneAtSlot(draggedRune.runeData, slotIndex);
            if (equipSuccess && draggedRune.sourceSlotIndex != -1 && draggedRune.sourceSlotIndex != slotIndex)
            {
                Player.Instance.UnequipRuneAtSlot(draggedRune.sourceSlotIndex);
            }
        }

        if (equipSuccess && menuManager != null)
        {
            // Rebuilds the grid and updates stats automatically
            menuManager.RefreshUI();
        }
    }
}
