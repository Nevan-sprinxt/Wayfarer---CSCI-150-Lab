using UnityEngine;
using UnityEngine.UI;

public class WeaponTextScript : MonoBehaviour
{
    public Player wayfarer;
    public Text CurrWeapon;

    public Weapon Weapon1;
    public Text Weapon1Text;
    public Text Attack1;
    public Text Defense1;
    public Text CritRate1;
    public Text CritDamage1;

    public Weapon Weapon2;
    public Text Weapon2Text;
    public Text Attack2;
    public Text Defense2;
    public Text CritRate2;
    public Text CritDamage2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wayfarer = Player.Instance;
        CurrWeapon.text = wayfarer.GetEquippedWeapon().getWeaponName();

        //Weapon 1 text
        Weapon1Text.text = Weapon1.getWeaponName();
        Attack1.text = Weapon1.getWeaponAttack().ToString();
        Defense1.text = Weapon1.getWeaponDefense().ToString();
        CritRate1.text = Weapon1.getWeaponCritRate().ToString();
        CritDamage1.text = Weapon1.getWeaponCritDamage().ToString();

        //Weapon 2 text
        Weapon2Text.text = Weapon2.getWeaponName();
        Attack2.text = Weapon2.getWeaponAttack().ToString();
        Defense2.text = Weapon2.getWeaponDefense().ToString();
        CritRate2.text = Weapon2.getWeaponCritRate().ToString();
        CritDamage2.text = Weapon2.getWeaponCritDamage().ToString();
    }

    void Update()
    {
        if(CurrWeapon.text != wayfarer.GetEquippedWeapon().getWeaponName())
        {
            CurrWeapon.text = wayfarer.GetEquippedWeapon().getWeaponName();
        }
    }
}
