using UnityEngine;

public class BanishEnemyScript : MonoBehaviour
{
    public SceneChangeScript change;
    public GameObject enemy;
    //Have enemies not there by default, turn them on as long as we aren't returning from combat
    void Start()
    {
        change = FindFirstObjectByType<SceneChangeScript>();
        if (change != null)
        {
            if(change.lastScene !="Combat Scene NG")
            {
                enemy.SetActive(true);
            }
        }
        else
        {
            Debug.LogWarning("Can't find the scenechanger to baninsh enemy");
        }
    }


}
