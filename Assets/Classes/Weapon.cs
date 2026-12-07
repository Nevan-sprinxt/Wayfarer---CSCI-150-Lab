using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]

public class Weapon : ScriptableObject
{
    [SerializeField] protected string weaponName;
    [SerializeField] protected int level;
    [SerializeField] protected int weaponAttack; 
    [SerializeField] protected int weaponDefense;
    [SerializeField] protected double weaponCritRate;
    [SerializeField] protected double weaponCritDamage;
    [SerializeField] protected int maxStrain;

    [Header("Rune Loadout")]
    [SerializeField] private int baseRuneSlots = 8;
    [SerializeField] private Rune[] runeSlots;

    [Header("Vápnminni (Weapon Resonance)")]
    [TextArea(2, 4)]
    [SerializeField] private string weaponMemoryLore; // Story/memory of the previous wielder

    [Tooltip("Index 0: Slot 1, Index 1: Slot 2, Index 2: Slot 3, Index 3: Ultimate (50 Ond)")]
    [SerializeField] private Ability[] weaponAbilities = new Ability[4];

    private void OnEnable()
    {
        if (runeSlots == null || runeSlots.Length == 0)
        {
            runeSlots = new Rune[baseRuneSlots];
        }
    }

    // --- Vápnminni Getters & Helpers ---

    public string GetWeaponMemoryLore() => weaponMemoryLore;

    public Ability[] GetResonantAbilities()
    {
        return weaponAbilities;
    }

    public Ability GetAbilityForSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= weaponAbilities.Length) return null;
        return weaponAbilities[slotIndex];
    }

    public Weapon()
    {
        weaponName = "Fist";
        level = 0;
        weaponAttack = 0;
        weaponDefense = 0;
        maxStrain = 0;
    }

    public Weapon(string name, int atk, int def, double critRate, double critDmg)
    {
        weaponName = name;
        weaponAttack = atk;
        weaponDefense = def;
        weaponCritRate = critRate;
        weaponCritDamage = critDmg;
    }

    public string getWeaponName() { return weaponName; }
    public int getWeaponAttack()
    {
        return Mathf.RoundToInt(CalculateStat(StatType.Attack, weaponAttack));
    }
    public int getWeaponDefense()
    {
        return Mathf.RoundToInt(CalculateStat(StatType.Defense, weaponDefense));
    }
    public double getWeaponCritRate()
    {
        return (double)CalculateStat(StatType.CritRate, (float)weaponCritRate);
    }
    public double getWeaponCritDamage()
    {
        return (double)CalculateStat(StatType.CritDamage, (float)weaponCritDamage);
    }

    public void calcMaxStrain(int level) //Function that calculates the maximum strain of the weapon based on its level, this is a placeholder for now until we determine how to calculate it
    {
        maxStrain = level * 10; //Placeholder calculation, we can change this later
    }

    public int GetCurrentStrain()
    {
        int totalStrain = 0;
        foreach (Rune rune in runeSlots)
        {
            if (rune != null)
            {
                totalStrain += rune.Strain;
            }
        }
        return totalStrain;
    }

    public int calculateRuneSlots(int level) //Function that calculates the number of rune slots the weapon has based on its level, this is a placeholder for now until we determine how to calculate it
    {
        return baseRuneSlots + (level / 5); //Placeholder calculation, we can change this later
    }
    
    public void levelUp() //Function that increases the level of the weapon by the passed in amount, usually determined by items or abilities
    {
        level++;
        int slots = calculateRuneSlots(level);
        System.Array.Resize(ref runeSlots, slots);
    }

    public void recalculateStats(int level) //Function that recalculates the stats of the weapon based on its level, this is a placeholder for now until we determine how to calculate it
    {
        weaponAttack = level * 5; //Placeholder calculation, we can change this later
        weaponDefense = level * 2; //Placeholder calculation, we can change this later
    }

    public float CalculateStat(StatType targetStat, float baseValue)
    {
        float totalModBonus = 0f;

        // Loop through the fixed rune slots array
        foreach (Rune rune in runeSlots)
        {
            if (rune == null) continue;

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

        // Calculate strain excluding the slot we are currently replacing
        int currentStrainWithoutSlot = 0;
        for (int i = 0; i < runeSlots.Length; i++)
        {
            if (i != slotIndex && runeSlots[i] != null)
            {
                currentStrainWithoutSlot += runeSlots[i].Strain;
            }
        }

        if (currentStrainWithoutSlot + newRune.Strain > maxStrain)
        {
            Debug.LogWarning($"Cannot equip {newRune.RuneName}: exceeds weapon strain capacity ({maxStrain})!");
            return false;
        }

        runeSlots[slotIndex] = newRune;
        return true;
    }

    public void UnequipRuneAtSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < runeSlots.Length)
        {
            runeSlots[slotIndex] = null;
        }
    }
}
