using UnityEngine;

public enum AbilitySlot { Slot1_Attack, Slot2_Defense, Slot3_Utility, Ultimate }

[CreateAssetMenu(fileName = "NewAbility", menuName = "Scriptable Objects/Ability")]
public class Ability : ScriptableObject
{
    [Header("Ability Info")]
    public string abilityName;
    public AbilitySlot slot;
    [TextArea(2, 4)] public string abilityDescription;
    public Sprite abilityIcon;

    [Header("Economy & Combat")]
    [Tooltip("Ultimate ability (Slot 4) costs 50 Ond at base, unarmed. Others cost less.")]
    public float energyCost = 25f;
    public float baseCooldown = 3f;
    public float basePower = 100f; // Scaled by Player's Ability Strength

    // Virtual method that can be overridden for unique spell effects
    public virtual void Cast(Entity caster, Entity target)
    {
        Debug.Log($"{caster.name} used {abilityName}!");
    }
}
