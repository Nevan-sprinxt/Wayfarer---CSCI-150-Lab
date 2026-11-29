using UnityEngine;

public class ChangeToSaveRoomScript : MonoBehaviour
{
    public SceneChangeScript change;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Put name of scene you want to switch to here and make sure
        //to add it to the build profile
        change = FindFirstObjectByType<SceneChangeScript>();
        change.ChangeSceneByName("SaveRoom");
        // Debug.Log("YAP");
    }
}
