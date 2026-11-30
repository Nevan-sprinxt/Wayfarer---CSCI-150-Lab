using UnityEngine;

[CreateAssetMenu(fileName = "NewDamageAbility", menuName = "Scriptable Objects/Abilities/Damage Ability")]
public class DamageAbility : Ability
{
    [Header("Ability Power Settings")]
    [SerializeField] private int baseAbilityPower = 50; // Standalone base damage independent of physical attack
    [SerializeField] private float scalingMultiplier = 1.5f; // Multiplier for Ability Strength or scaling stats

    public override void Cast(Entity caster, Entity target)
    {
        base.Cast(caster, target);

        if (target == null)
        {
            Debug.LogWarning($"{abilityName}: No target available to attack!");
            return;
        }

        // Cast caster to Player to fetch Ability Strength if available, or default to 1.0
        float abilityStrengthBonus = 1.0f;
        Player playerCaster = caster as Player;
        if (playerCaster != null)
        {
            abilityStrengthBonus = (float)playerCaster.GetAbilityStrength();
        }

        // Calculate final ability damage: (Base Power * Scaling) * Ability Strength Modifier - Target Defense (or Resistance)
        int rawDamage = Mathf.RoundToInt((baseAbilityPower * scalingMultiplier) * abilityStrengthBonus);

        // You can choose whether ability damage uses physical defense or a separate magic/energy defense stat
        int finalDamage = Mathf.Max(0, rawDamage - target.getDefense());

        target.takeDamage(finalDamage);

        string logMessage = $"{caster.name} used {abilityName}, dealing {finalDamage} damage to {target.name}!";

        if (playerCaster != null)
        {
            playerCaster.LogToCombat(logMessage);
        }

       // Debug.Log($"{caster.name} unleashed {abilityName}, dealing {finalDamage} ability damage to {target.name} (Base Power: {baseAbilityPower})!");
    }
}
