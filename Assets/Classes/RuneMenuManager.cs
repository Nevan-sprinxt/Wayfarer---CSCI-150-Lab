using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RuneMenuManager : MonoBehaviour
{
    [Header("Mode Toggle")]
    public bool isEditingPlayer = false; // False = Weapon Mods, True = Player Mods

    [Header("UI Containers")]
    [SerializeField] private RuneSlotUI[] uiSlots = new RuneSlotUI[8]; // Assign Slot_0 through Slot_7
    [SerializeField] private Transform unequippedPoolContent;          // The 'Content' object of your Inventory ScrollView
    [SerializeField] private GameObject runeCardPrefab;                // Prefab with DraggableRuneUI attached

    [Header("Player Inventory (Owned Runes)")]
    [SerializeField] private List<Rune> ownedRunes = new List<Rune>(); // Populate with the player's collected runes

    [Header("Stats Display (Optional)")]
    [SerializeField] private TextMeshProUGUI statsPreviewText;

    private void OnEnable()
    {
        RefreshUI();
    }

    // Hook this up to a UI Tab Button ("Player Mods" vs "Weapon Mods")
    public void SwitchModTarget(bool editPlayer)
    {
        isEditingPlayer = editPlayer;
        RefreshUI();
    }

    public void RefreshUI()
    {
        // 1. Clear all existing visual cards from the 8 slots and the inventory pool
        foreach (RuneSlotUI slot in uiSlots)
        {
            slot.isPlayerSlot = isEditingPlayer;
            foreach (Transform child in slot.transform)
            {
                Destroy(child.gameObject);
            }
        }

        foreach (Transform child in unequippedPoolContent)
        {
            Destroy(child.gameObject);
        }

        // 2. Fetch the active 8-slot array from either Player or Weapon
        Rune[] activeLoadout = null;
        if (isEditingPlayer)
        {
            activeLoadout = Player.Instance.GetRuneSlots();
        }
        else if (Player.Instance.GetEquippedWeapon() != null)
        {
            activeLoadout = Player.Instance.GetEquippedWeapon().GetRuneSlots();
        }

        // Track which runes are currently slotted so we don't duplicate them in the unequipped pool
        List<Rune> currentlySlotted = new List<Rune>();

        // 3. Populate the 8 Mod Slots
        if (activeLoadout != null)
        {
            for (int i = 0; i < uiSlots.Length; i++)
            {
                if (i < activeLoadout.Length && activeLoadout[i] != null)
                {
                    CreateRuneCard(activeLoadout[i], uiSlots[i].transform, i);
                    currentlySlotted.Add(activeLoadout[i]);
                }
            }
        }

        // 4. Populate the Unequipped Inventory Pool (Filtered by Player vs Weapon)
        foreach (Rune rune in ownedRunes)
        {
            if (rune == null) continue;

            // Only show Player runes when editing Player, and Weapon runes when editing Weapon
            if (rune.IsAbilityRune != isEditingPlayer) continue;

            // Skip if already equipped in one of the 8 slots
            if (currentlySlotted.Contains(rune)) continue;

            CreateRuneCard(rune, unequippedPoolContent, -1);
        }

        UpdateStatsDisplay();
    }

    private void CreateRuneCard(Rune runeData, Transform parentContainer, int slotIdx)
    {
        GameObject cardObj = Instantiate(runeCardPrefab, parentContainer);

        DraggableRuneUI dragScript = cardObj.GetComponent<DraggableRuneUI>();
        dragScript.runeData = runeData;
        dragScript.sourceSlotIndex = slotIdx;
        dragScript.menuManager = this;

        // Update the card's UI text (Assumes a TextMeshProUGUI child on the prefab)
        TextMeshProUGUI label = cardObj.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null)
        {
            label.text = $"{runeData.RuneName}\n(Strain: {runeData.Strain})";
        }
    }

    public void UpdateStatsDisplay()
    {
        if (statsPreviewText == null || Player.Instance == null) return;

        if (isEditingPlayer)
        {
            statsPreviewText.text = $"Max HP: {Player.Instance.GetMaxHealth()}\n" +
                                    $"Defense: {Player.Instance.getDefense()}\n" +
                                    $"Ability Str: {Player.Instance.GetAbilityStrength() * 100f}%";
        }
        else
        {
            Weapon w = Player.Instance.GetEquippedWeapon();
            if (w != null)
            {
                statsPreviewText.text = $"{w.getWeaponName()} (Strain: {w.GetCurrentStrain()})\n" +
                                        $"Attack: {w.getWeaponAttack()}\n" +
                                        $"Crit Rate: {w.getWeaponCritRate() * 100.0:F0}%\n" +
                                        $"Crit Dmg: {w.getWeaponCritDamage():F1}x";
            }
            else
            {
                statsPreviewText.text = "No Weapon Equipped";
            }
        }
    }
}
