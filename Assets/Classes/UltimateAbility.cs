using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewUltimateAbility", menuName = "Scriptable Objects/Abilities/Ultimate Ability")]
public class UltimateAbility : Ability
{
    [Header("Ultimate Resonance Settings")]
    [SerializeField] private int baseResonancePower = 150; // High base damage or magnitude fitting an ultimate
    [SerializeField] private float memoryScalingMultiplier = 2.0f; // Amplified scaling from weapon memories
    [TextArea(2, 4)]
    [SerializeField] private string resonanceManifestationText; // Lore text printed to the combat log when cast

    public override void Cast(Entity caster, Entity target)
    {
        base.Cast(caster, target);

        if (target == null)
        {
            Debug.LogWarning($"{abilityName}: No target available for ultimate resonance!");
            return;
        }

        // Factor in Ability Strength if available
        float abilityStrengthBonus = 1.0f;
        Player playerCaster = caster as Player;
        if (playerCaster != null)
        {
            abilityStrengthBonus = (float)playerCaster.GetAbilityStrength();
        }

        // Calculate peak ultimate impact
        int rawUltimateDamage = Mathf.RoundToInt((baseResonancePower * memoryScalingMultiplier) * abilityStrengthBonus);
        int finalDamage = Mathf.Max(0, rawUltimateDamage - target.getDefense());

        target.takeDamage(finalDamage);

        string logMessage = $"{caster.name} invoked Resonance, using {abilityName} and dealing {finalDamage} damage to {target.name}!";

        if (playerCaster != null)
        {
            playerCaster.LogToCombat(logMessage);
        }
        // Print the memory resonance flavor text to your combat log or console
        //Debug.Log($"<color=cyan><b>ULTIMATE RESONANCE:</b></color> {caster.name} channels {abilityName}! \"{resonanceManifestationText}\" Dealt {finalDamage} memory-forged damage to {target.name}!");
    }
}
