using UnityEngine;

public class ChangeWeaponScript : MonoBehaviour
{
    public Player wayfarer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Player smackTheWayfarer()
    {
        // If already assigned, return it immediately
        if (wayfarer != null) return wayfarer;

        // Try searching the scene
        wayfarer = FindAnyObjectByType<Player>();

        // If still null, try the instance fallback
        if (wayfarer == null)
        {
            wayfarer = Player.Instance;
        }

        // Final safety log if everything failed
        if (wayfarer == null)
        {
            Debug.LogError("BattleMenuManager: 'player' reference is still NULL! Smack em the hell awake.");
        }

        return wayfarer;
    }

    void Start()
    {

        wayfarer = Player.Instance;
    }

    public void equipWeapon(Weapon newWeapon)
    {
        smackTheWayfarer();
        if (newWeapon == wayfarer.GetEquippedWeapon())
        {
            Debug.Log("Already equiped");
            return;
        }
        else
        {
            wayfarer.UnequipWeapon();
            wayfarer.EquipWeapon(newWeapon);
            Debug.Log("Equiped!");
        }
    }
}
