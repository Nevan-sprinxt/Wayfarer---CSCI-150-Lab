using UnityEngine;

[CreateAssetMenu(fileName = "NewBuffAbility", menuName = "Scriptable Objects/Abilities/Buff Ability")]
public class BuffAbility : Ability
{
    [Header("Defensive Buff Properties")]
    [SerializeField] private int baseDefensePower = 50; // The pool value of the shield / flat damage mitigation
    [SerializeField] private float scalingMultiplier = 1.0f;
    [SerializeField] private int durationTurns = 2; // How long the ward persists

    public override void Cast(Entity caster, Entity target)
    {
        base.Cast(caster, target);

        // Calculate the effective shield / defense power using Ability Strength if desired
        float abilityStrengthBonus = 1.0f;
        Player playerCaster = caster as Player;
        if (playerCaster != null)
        {
            abilityStrengthBonus = (float)playerCaster.GetAbilityStrength();
        }

        int finalShieldAmount = Mathf.RoundToInt((baseDefensePower * scalingMultiplier) * abilityStrengthBonus);

        caster.ApplyShield(finalShieldAmount, durationTurns);

        string logMessage = $"{caster.name} invoked {abilityName}, generating a defensive ward of {finalShieldAmount} points for {durationTurns} turns!";
        if (playerCaster != null)
        {
            playerCaster.LogToCombat(logMessage);
        }

        //Debug.Log($"{caster.name} cast {abilityName}, generating a defensive ward of {finalShieldAmount} points for {durationTurns} turns!");
    }
}
