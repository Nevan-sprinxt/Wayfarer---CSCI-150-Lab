using UnityEngine;

public class ChangeToOverWorldScript : MonoBehaviour
{
    public SceneChangeScript change;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Put name of scene you want to switch to here and make sure
        //to add it to the build profile
        change = FindFirstObjectByType<SceneChangeScript>();
        change.ChangeSceneByName("OverworldProto");
        // Debug.Log("YAP");
    }

    public void FromBattle()
    {
        change = FindFirstObjectByType<SceneChangeScript>();
        change.ChangeSceneByName("OverworldProto");
    }
}
