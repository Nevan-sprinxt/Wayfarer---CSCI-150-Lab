using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeToOverWorldScript : MonoBehaviour
{
    public SceneChangeScript change;
    string fromScene;
    public GameObject spawnpoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Put name of scene you want to switch to here and make sure
        //to add it to the build profile
        change = FindFirstObjectByType<SceneChangeScript>();
        Scene activeScene = SceneManager.GetActiveScene();
        fromScene=activeScene.name;
        if (fromScene == "SaveRoom")
        {
            change.LoadSavedScene("OverworldProto", spawnpoint.transform.position);
        }
        else
        {
            change.ChangeSceneByName("OverworldProto");
        }
        Debug.Log("YAP");
    }

    public void FromBattle()
    {
        change = FindFirstObjectByType<SceneChangeScript>();
        change.ChangeSceneByName("OverworldProto");
    }
}
