using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUIManager : MonoBehaviour
{
    [Header("Main Panels")]
    [SerializeField] private GameObject mainInventoryView;
    [SerializeField] private RuneMenuManager runeMenuManager; // Your existing 8-slot drag & drop manager

    [Header("Character Sheet UI")]
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private TextMeshProUGUI equippedWeaponNameText;
    [SerializeField] private GameObject weaponActionSubmenu; // Small popup with "Switch Weapon" and "Runes"

    [Header("Item List UI")]
    [SerializeField] private Transform itemListContent;
    [SerializeField] private GameObject itemEntryPrefab; // Button with Name + Description text
    [SerializeField] private TextMeshProUGUI selectedItemDescriptionText;

    [Header("Player Inventory Data")]
    [SerializeField] private List<Weapon> ownedWeapons = new List<Weapon>();

    private bool isSelectingWeaponToSwitch = false;

    private void OnEnable()
    {
        OpenMainInventory();
    }

    public void OpenMainInventory()
    {
        if (runeMenuManager != null) runeMenuManager.gameObject.SetActive(false);
        if (weaponActionSubmenu != null) weaponActionSubmenu.SetActive(false);

        mainInventoryView.SetActive(true);
        isSelectingWeaponToSwitch = false;

        RefreshCharacterSheet();
        PopulateItemList();
    }

    public void RefreshCharacterSheet()
    {
        Player p = Player.Instance;
        if (p == null) return;

        statsText.text = $"HP: {p.getCurrentHealth()} / {p.GetMaxHealth()}\n" +
                         $"Attack: {p.getAttack()}\n" +
                         $"Defense: {p.getDefense()}\n" +
                         $"Crit Rate: {p.getCritRate() * 100.0:F0}%\n" +
                         $"Crit Dmg: {p.getCritDamage():F1}x\n" +
                         $"Ability Str: {p.GetAbilityStrength() * 100.0:F0}%";

        Weapon equipped = p.GetEquippedWeapon();
        equippedWeaponNameText.text = (equipped != null) ? equipped.getWeaponName() : "Bare-Handed (None)";
    }

    // --- Weapon Slot & Submenu Actions ---

    // Hook to the Equipped Weapon Slot Button on the Character Sheet
    public void OnClickEquippedWeaponSlot()
    {
        // Toggle the small Switch Weapon / Runes submenu
        weaponActionSubmenu.SetActive(!weaponActionSubmenu.activeSelf);
    }

    // Hook to the "Switch Weapon" button inside weaponActionSubmenu
    public void OnClickSwitchWeaponOption()
    {
        weaponActionSubmenu.SetActive(false);
        isSelectingWeaponToSwitch = true;
        selectedItemDescriptionText.text = "Select a weapon from the list to equip it.";
        PopulateItemList();
    }

    // Hook to the "Runes" button inside weaponActionSubmenu
    public void OnClickWeaponRunesOption()
    {
        if (Player.Instance.GetEquippedWeapon() == null)
        {
            selectedItemDescriptionText.text = "Equip a weapon first before modifying weapon runes!";
            weaponActionSubmenu.SetActive(false);
            return;
        }

        OpenRuneSubmenu(editPlayer: false);
    }

    // Hook to the "Character Runes" button on the Character Sheet
    public void OnClickCharacterRunesButton()
    {
        OpenRuneSubmenu(editPlayer: true);
    }

    private void OpenRuneSubmenu(bool editPlayer)
    {
        weaponActionSubmenu.SetActive(false);
        mainInventoryView.SetActive(false);

        runeMenuManager.isEditingPlayer = editPlayer;
        runeMenuManager.gameObject.SetActive(true);
        runeMenuManager.RefreshUI();
    }

    // --- Item List Population ---

    private void PopulateItemList()
    {
        foreach (Transform child in itemListContent)
        {
            Destroy(child.gameObject);
        }

        // Add an "Unequip Weapon" entry at the top if switching weapons
        if (isSelectingWeaponToSwitch && Player.Instance.GetEquippedWeapon() != null)
        {
            CreateItemEntry("Unequip Weapon", "Fight bare-handed.", () =>
            {
                Player.Instance.EquipWeapon(null);
                isSelectingWeaponToSwitch = false;
                RefreshCharacterSheet();
                PopulateItemList();
            });
        }

        // Populate owned weapons
        foreach (Weapon weapon in ownedWeapons)
        {
            if (weapon == null) continue;

            string desc = $"ATK: {weapon.getWeaponAttack()} | DEF: {weapon.getWeaponDefense()} | Crit: {weapon.getWeaponCritRate() * 100:F0}%";

            CreateItemEntry(weapon.getWeaponName(), desc, () =>
            {
                selectedItemDescriptionText.text = $"{weapon.getWeaponName()}\n{desc}";

                if (isSelectingWeaponToSwitch)
                {
                    Player.Instance.EquipWeapon(weapon);
                    isSelectingWeaponToSwitch = false;
                    RefreshCharacterSheet();
                    PopulateItemList();
                }
            });
        }
    }

    private void CreateItemEntry(string itemName, string description, UnityEngine.Events.UnityAction onClickAction)
    {
        GameObject entry = Instantiate(itemEntryPrefab, itemListContent);

        // Assumes prefab has two TextMeshProUGUI components: [0] = Name, [1] = Short Description
        TextMeshProUGUI[] texts = entry.GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length > 0) texts[0].text = itemName;
        if (texts.Length > 1) texts[1].text = description;

        Button btn = entry.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(onClickAction);
        }
    }
}
