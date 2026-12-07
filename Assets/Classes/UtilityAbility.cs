using UnityEditor.ShaderApiReflection;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUtilityAbility", menuName = "Scriptable Objects/Abilities/Utility Ability")]
public class UtilityAbility : Ability
{
    public enum UtilityType { MultiHitDamage, DebuffOrCrowdControl }

    [Header("Utility Configuration")]
    [SerializeField] private UtilityType utilityType;
    [SerializeField] private int basePowerOrDuration = 30; // Base damage per hit OR turns of CC/Debuff duration
    [SerializeField] private float scalingMultiplier = 1.0f;

    [Header("Multi-Hit Settings (If MultiHitDamage)")]
    [SerializeField] private int hitCount = 3; // e.g., Aqua Strike hitting 3 times

    [Header("Debuff Settings (If DebuffOrCrowdControl)")]
    [SerializeField] private StatType statToDebuff;
    [SerializeField] private float debuffPercent = 0.20f; // e.g., 20% reduction

    public override void Cast(Entity caster, Entity target)
    {
        base.Cast(caster, target);

        if (target == null)
        {
            Debug.LogWarning($"{abilityName}: No target available for utility effect!");
            return;
        }

        // Factor in Ability Strength if available
        float abilityStrengthBonus = 1.0f;
        Player playerCaster = caster as Player;
        if (playerCaster != null)
        {
            abilityStrengthBonus = (float)playerCaster.GetAbilityStrength();
        }

        int calculatedPower = Mathf.RoundToInt((basePowerOrDuration * scalingMultiplier) * abilityStrengthBonus);
        string logMessage = "";

        switch (utilityType)
        {
            case UtilityType.MultiHitDamage:
                // Handle multi-hit sequence (e.g., Aqua Strike)
                int damagePerHit = Mathf.Max(0, calculatedPower - target.getDefense());
                int totalDamage = damagePerHit * hitCount;

                for (int i = 0; i < hitCount; i++)
                {
                    target.takeDamage(damagePerHit);
                }
                logMessage = $"{caster.name} unleashed {abilityName}, striking {target.name} {hitCount} times for {totalDamage} total damage!";
                //Debug.Log($"{caster.name}'s {abilityName} struck {target.name} {hitCount} times for a total of {totalDamage} damage!");
                break;

            case UtilityType.DebuffOrCrowdControl:
                // Handle crowd control duration or stat reduction (e.g., Earth Bind)
                int duration = Mathf.Max(1, calculatedPower); // Treated as turn duration or intensity
                logMessage = $"{caster.name} applied {abilityName}, binding {target.name} for {calculatedPower} turns.";
                //Debug.Log($"{caster.name} applied {abilityName} to {target.name}! Effect: {statToDebuff} reduced by {debuffPercent * 100}% for {duration} turns.");
                break;
        }
        if (playerCaster != null)
        {
            playerCaster.LogToCombat(logMessage);
        }
    }
}