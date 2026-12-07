using UnityEngine;
using UnityEngine.UI;

public class PauseInfoScript : MonoBehaviour
{
    //Basic info
    public Player wayfarer;
    public Text playerHPText;
    public Text playerMaxHPText;
    public Text playerOndText;
    public Text playerMaxOndText;
    public Text currentWeaponText;

    //Physical stats
    public Text Attack;
    public Text Defense;
    public Text CritRate;
    public Text CritDamage;

    //Magical stats
    public Text AbilityStrength;
    public Text AbilityEfficiency;
    public Text AbilityRange;
    public Text AbilityPrecision;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //wayfarer = FindAnyObjectByType<Player>();//Player.Instance;
        wayfarer = Player.Instance;
        playerMaxHPText.text = wayfarer.getMaxHealth().ToString();
        playerHPText.text = wayfarer.getCurrentHealth().ToString();
        playerMaxOndText.text = wayfarer.GetOnd().ToString();
        playerOndText.text = wayfarer.GetCurrentOnd().ToString();
        currentWeaponText.text = wayfarer.GetEquippedWeapon().getWeaponName();

         //Physical stats
        Attack.text = wayfarer.GetEquippedWeapon().getWeaponAttack().ToString();//Player has no attack 
        Defense.text = (wayfarer.getDefense() + wayfarer.GetEquippedWeapon().getWeaponDefense()).ToString();//Total defense
        CritRate.text = wayfarer.GetEquippedWeapon().getWeaponCritRate().ToString();
        CritDamage.text = wayfarer.GetEquippedWeapon().getWeaponCritDamage().ToString();

        //Magical stats, unmodified for now
        //AbilityStrength.text = wayfarer.get;
        //AbilityEfficiency.text = wayfarer.get;
        //AbilityRange.text = wayfarer.get;
        //AbilityPrecision.text = wayfarer.get;
    }

    //// Update is called once per frame
    //void Update()
    //{
        
    //}

    public void refresh()//Lets us call this function to update when needed instead of constantly checking for updates
    {
        wayfarer = Player.Instance;
        playerMaxHPText.text = wayfarer.getMaxHealth().ToString();
        playerHPText.text = wayfarer.getCurrentHealth().ToString();
        currentWeaponText.text = wayfarer.GetEquippedWeapon().getWeaponName();
        playerOndText.text = wayfarer.GetCurrentOnd().ToString();
    }
}
