using UnityEngine;

public enum StatType
{
    None, Attack, Defense, MaxHealth, CritRate, CritDamage, AbilityStrength, AbilityPrecision, AbilityRange, AbilityEfficiency, Ond
}

[CreateAssetMenu(fileName = "Rune", menuName = "Scriptable Objects/Rune")]
public class Rune : ScriptableObject
{
    [SerializeField] private string runeName;
    [SerializeField] private bool isAbilityRune;
    [SerializeField] private StatType statAffected1;
    [SerializeField] private double statChangePercent1;
    [SerializeField] private StatType statAffected2;
    [SerializeField] private double statChangePercent2;
    [SerializeField] private int strain;

    public string RuneName => runeName;
    public bool IsAbilityRune => isAbilityRune;
    public StatType StatAffected1 => statAffected1;
    public double StatChangePercent1 => statChangePercent1;
    public StatType StatAffected2 => statAffected2;
    public double StatChangePercent2 => statChangePercent2;
    public int Strain => strain;

    public virtual void ApplyStats(Player player) { }
    public virtual void RemoveStats(Player player) { }
}
