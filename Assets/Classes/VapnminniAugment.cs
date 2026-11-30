using UnityEngine;

[System.Serializable]
public struct WeaponAbilityOverride
{
    public AbilitySlot targetSlot;
    public Ability replacementAbility; // If assigned, replaces the base ability entirely
    public string alteredAbilityName;  // Or modifies name/scaling if keeping the base
    public float damageMultiplier;
}

// Add this concept into your Weapon class architecture
public class WeaponAbilityData : MonoBehaviour
{
    [Header("Vápnminni (Weapon Resonance)")]
    public string weaponLoreMemory; // Flavor text of the previous user's memory
    public Ability[/* 4 */] weaponResonantAbilities = new Ability[4]; // Weapon-specific 4-ability kit
}
