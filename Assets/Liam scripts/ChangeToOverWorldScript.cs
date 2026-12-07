using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeToOverWorldScript : MonoBehaviour
{
    public SceneChangeScript change;
    string fromScene;
    public GameObject spawnpoint;

    [SerializeField] private QuestManager questManager;//To complete the quest
    
    void Start()
    {
        questManager = FindAnyObjectByType<QuestManager>();
        if (questManager == null)
        {
            Debug.LogError("QuestManager not found in the scene. Please ensure there is a QuestManager in the scene.");
            return;
        }
    }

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
        questManager.UpdateObjective("100", "DefSlime", 1);
        change.ChangeSceneByName("OverworldProto");
    }
}
