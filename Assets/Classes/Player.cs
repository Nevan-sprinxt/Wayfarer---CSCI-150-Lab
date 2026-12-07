using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    [SerializeField] private Weapon startingWeapon;
    [SerializeField] public Weapon noWeapon;
    private Weapon equippedWeapon;

    public EndAndHealthScript display;

    public static Player Instance { get; private set; }

    [Header("Rune Loadout")]
    [SerializeField] private int baseRuneSlots = 8;
    [SerializeField] private Rune[] runeSlots;

    [Header("Unarmed Base Abilities (4 Slots)")]
    [Tooltip("0: Fireball, 1: Ice Ward, 2: Earth Bind, 3: Ultimate (Vápnminni / Resonance)")]
    [SerializeField] private Ability[] unarmedAbilities = new Ability[4];

    [Header("Combat Economy")]
    [SerializeField] private float currentOnd;

    [Header("Ond Regeneration")]
    [SerializeField] private float oNdRegenRate = 15f; // Amount recovered per turn
    [SerializeField] private float maxOnd = 100f;       // Maximum cap for Ond

    public void RegenerateOnd()
    {
        currentOnd = Mathf.Min(maxOnd, currentOnd + oNdRegenRate);
        Debug.Log($"{name} recovered {oNdRegenRate} Ond. Current Ond: {currentOnd}/{maxOnd}");
    }

    private void Start()
    {
        // If the player hasn't taken damage yet (still at base 600), bump them to their rune-boosted max
        if (currentHealth == 600 && GetMaxHealth() > 600)
        {
            currentHealth = GetMaxHealth();
        }
    }

    private void Awake()
    {
        //maxHealth = GetMaxHealth();
        //maxHealth = 600;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        maxHealth = GetMaxHealth();

        // Sustained Damage Check: Only initialize to max health if it hasn't been set yet
        if (currentHealth <= 0)
            {
                currentHealth = maxHealth;
            }

        attack = 0;
        defense = 150;
        critRate = 0;
        critDamage = 0;

        abilityStrength =   1.00;
        abilityEfficiency = 1.00;
        abilityRange =      1.00;
        abilityPrecision =  1.00;
        ond = 100;
        currentOnd = (float)GetOnd();

        if (startingWeapon != null)
        {
            EquipWeapon(startingWeapon);
        }
        else
        {
            Debug.Log("No starting weapon assigned in Inspector. Player is bare-handed.");
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        if (runeSlots == null || runeSlots.Length == 0)
        {
            runeSlots = new Rune[baseRuneSlots];
        }
    }

    public void ValidateHealthOnLoad()
    {
        int max = GetMaxHealth();
        currentHealth = Mathf.Clamp(currentHealth, 0, max);
    }

    public Ability GetActiveAbility(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= 4) return null;

        if (equippedWeapon != null)
        {
            Ability weaponAbility = equippedWeapon.GetAbilityForSlot(slotIndex);
            if (weaponAbility != null)
            {
                return weaponAbility; // Weapon memory resonance overrides unarmed ability
            }
        }

        return unarmedAbilities[slotIndex];
    }

    public Ability[] GetCurrentAbilityLoadout()
    {
        Ability[] loadout = new Ability[4];
        for (int i = 0; i < 4; i++)
        {
            loadout[i] = GetActiveAbility(i);
        }
        return loadout;
    }

    public override int getCurrentHealth()
    {
        // Ensures current health stays clamped within the modded max health bounds
        return Mathf.Min(currentHealth, GetMaxHealth());
    }

    public Weapon GetEquippedWeapon()
    {
        return equippedWeapon;
    }

    public int GetMaxHealth()
    {
        return Mathf.RoundToInt(CalculateStat(StatType.MaxHealth, 600f));
    }

    public override int getMaxHealth()
    {
        return GetMaxHealth();
    }

    public override int getAttack()
    {
        // If a weapon is equipped, attack matches the weapon's attack power. Bare hands = 0.
        return (equippedWeapon != null) ? equippedWeapon.getWeaponAttack() : 0;
    }

    public override int getDefense()
    {
        int weaponDefenseBonus = (equippedWeapon != null) ? equippedWeapon.getWeaponDefense() : 0;
        float totalBaseDefense = defense + weaponDefenseBonus; // 150 base + weapon bonus
        return Mathf.RoundToInt(CalculateStat(StatType.Defense, totalBaseDefense)); 
    }

    public override double getCritRate()
    {
        // Crit stats are unique to the weapon being wielded
        double baseCrit = (equippedWeapon != null) ? equippedWeapon.getWeaponCritRate() : 0.0;
        return CalculateStat(StatType.CritRate, (float)baseCrit);
    }

    public override double getCritDamage()
    {
        double baseCritDmg = (equippedWeapon != null) ? equippedWeapon.getWeaponCritDamage() : 0.0;
        return CalculateStat(StatType.CritDamage, (float)baseCritDmg);
    }

    public void EquipWeapon(Weapon newWeapon) // Placeholder equip/swap weapons during gameplay
    {
        equippedWeapon = newWeapon;
        int equippedAtk = (equippedWeapon != null) ? equippedWeapon.getWeaponAttack() : 0;
        Debug.Log($"Player equipped weapon with {equippedAtk} attack power.");
    }

    public void UnequipWeapon() // Placeholder equip/swap weapons during gameplay
    {
        equippedWeapon = noWeapon;
        int equippedAtk = (equippedWeapon != null) ? equippedWeapon.getWeaponAttack() : 0;
        Debug.Log($"Player equipped weapon with {equippedAtk} attack power.");
    }

    public double GetAbilityStrength()
    {
        return CalculateStat(StatType.AbilityStrength, 1.00f);
    }

    public double GetAbilityEfficiency()
    {
        return CalculateStat(StatType.AbilityEfficiency, 1.00f);
    }

    public double GetAbilityRange()
    {
        return CalculateStat(StatType.AbilityRange, 1.00f);
    }

    public double GetAbilityPrecision()
    {
        return CalculateStat(StatType.AbilityPrecision, 1.00f);
    }

    public double GetOnd()
    {
        //Note: Matches the 'Ond' enum capitalization in my StatType definition
        return CalculateStat(StatType.Ond, 100f);
    }

    public float GetCurrentOnd() => currentOnd;

    public float GetMaxOnd() => (float)GetOnd();

    public void SetCurrentOnd(float value)
    {
        currentOnd = Mathf.Clamp(value, 0f, (float)GetOnd());
    }
    public void RestoreMaxOnd()
    {
        currentOnd = (float)GetMaxOnd();
    }

    public void ModifyCurrentOnd(float amount)
    {
        currentOnd = Mathf.Max(0f, maxOnd + amount);
        currentOnd = Mathf.Clamp(currentOnd, 0f, maxOnd);
    }



    public void ModifyOnd(float amount)
    {
        currentOnd = Mathf.Clamp(currentOnd + amount, 0f, (float)GetOnd());
    }

    public bool TryCastAbility(int slotIndex, Entity target)
    {
        Ability abilityToCast = GetActiveAbility(slotIndex);
        if (abilityToCast == null)
        {
            Debug.LogWarning($"No ability assigned to slot {slotIndex + 1}!");
            return false;
        }

        // Check if player has enough Ond (Ultimate costs 50, others cost less)
        if (currentOnd < abilityToCast.energyCost)
        {
            Debug.LogWarning($"Not enough Ond! Need {abilityToCast.energyCost}, have {currentOnd}.");
            return false;
        }

        // Deduct Ond (factoring in Ability Efficiency if desired)
        float adjustedCost = abilityToCast.energyCost * (float)(1.0 / GetAbilityEfficiency());
        currentOnd -= adjustedCost;

        // Execute the ability effect
        abilityToCast.Cast(this, target);

        Debug.Log(display != null ? "Casted successfully!" : ""); // Keeps your display script referenced
        return true;
    }

    public bool CanEquipAbilityToSlot(Ability ability, int slotIndex)
    {
        if (ability == null) return true; // Clearing a slot is allowed

        // Ensure the ability's design role matches the target slot index
        return (int)ability.slot == slotIndex;
    }

    public float CalculateStat(StatType targetStat, float baseValue)
    {
        float totalModBonus = 0f;

        foreach (Rune rune in runeSlots)
        {
            if (rune == null) continue;

            // Add the decimal value directly (e.g., 0.9 for 90%)
            if (rune.StatAffected1 == targetStat)
            {
                totalModBonus += (float)rune.StatChangePercent1;
            }

            if (rune.StatAffected2 == targetStat)
            {
                totalModBonus += (float)rune.StatChangePercent2;
            }
        }
        return baseValue * (1.0f + totalModBonus);
    }

    public Rune[] GetRuneSlots()
    {
        return runeSlots;
    }

    public bool TryEquipRuneAtSlot(Rune newRune, int slotIndex)
    {
        if (newRune == null || slotIndex < 0 || slotIndex >= runeSlots.Length) return false;

        int oldMaxHealth = GetMaxHealth();

        runeSlots[slotIndex] = newRune;

        maxHealth = GetMaxHealth();
        int healthDifference = maxHealth - oldMaxHealth;
        if (healthDifference > 0)
        {
            currentHealth += healthDifference;
        }
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log($"Rune equipped at slot {slotIndex}. New Max Health: {maxHealth}");
        if (display != null)
        {
            display.UpdateUI();
        }

        return true;
    }

    public void UnequipRuneAtSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < runeSlots.Length)
        {
            runeSlots[slotIndex] = null;

            maxHealth = GetMaxHealth();
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            Debug.Log($"Rune unequipped from slot {slotIndex}. New Max Health: {maxHealth}");
            if (display != null)
            {
                display.UpdateUI();
            }
        }
    }

    public void LogToCombat(string message)
    {
        // If you have a reference to your display or BattleMenuManager, push it there:
        if (display != null)
        {
            // Example if your EndAndHealthScript or log script has a log function, 
            // or you can call BattleMenuManager directly.
            Debug.Log(message); // Temporary fallback or route to your UI text component
        }
        else
        {
            Debug.Log(message);
        }
    }
}
