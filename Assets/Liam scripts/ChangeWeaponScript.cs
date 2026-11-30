using UnityEngine;

public class ChangeWeaponScript : MonoBehaviour
{
    public Player wayfarer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wayfarer = Player.Instance;
    }

    public void equipWeapon(Weapon newWeapon)
    {
        if (wayfarer != null)
        {
            Debug.Log("No wayfarer");
            return;
        }
        if (newWeapon ==wayfarer.GetEquippedWeapon()) {
            Debug.Log("Already equiped");
            return;
        }
        wayfarer.EquipWeapon(newWeapon);
        Debug.Log("Equiped!");
    }
}
