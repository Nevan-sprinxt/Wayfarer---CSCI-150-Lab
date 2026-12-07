using UnityEngine;
using UnityEngine.UI;

public class RuneTextScript : MonoBehaviour
{
    public Player wayfarer;
    //public Text CurrWeapon;

    public Rune Rune1;
    public Text Rune1Text;
    public Text Stat11;
    public Text Change11;
    public Text Stat12;
    public Text Change12;
    public Text Strain1;

    public Rune Rune2;
    public Text Rune2Text;
    public Text Stat21;
    public Text Change21;
    public Text Stat22;
    public Text Change22;
    public Text Strain2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wayfarer = Player.Instance;

        //Weapon 1 text
        Rune1Text.text = Rune1.RuneName;
        Stat11.text = Rune1.StatAffected1.ToString()+ ": +" + (Rune1.StatChangePercent1 * 100f).ToString() +"%";
        //Change11.text = Rune1.StatChangePercent1.ToString();
        Stat12.text = Rune1.StatAffected2.ToString() + ": +" + (Rune1.StatChangePercent2 * 100f).ToString() + "%";
        //Change12.text = Rune1.StatChangePercent2.ToString();
        Strain1.text = Rune1.Strain.ToString();

        ////Weapon 2 text
        Rune2Text.text = Rune2.RuneName;
        Stat21.text = Rune2.StatAffected1.ToString() + ": +" + (Rune2.StatChangePercent1 * 100f).ToString() + "%";
        //Change21.text = Rune2.StatChangePercent1.ToString();
        Stat22.text = Rune2.StatAffected2.ToString() + ": +" + (Rune2.StatChangePercent2 * 100f).ToString() + "%";
        //Change22.text = Rune2.StatChangePercent2.ToString();
        Strain2.text = Rune2.Strain.ToString();
    }

    //void Update()
    //{
    //   // if (CurrWeapon.text != wayfarer.GetEquippedWeapon().getWeaponName())
    //   // {
    //    //    CurrWeapon.text = wayfarer.GetEquippedWeapon().getWeaponName();
    //  //  }
    //}
}
