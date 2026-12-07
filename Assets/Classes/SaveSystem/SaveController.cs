using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SaveController : MonoBehaviour
{
    [SerializeField] private Player playerObject;
    [SerializeField] private SceneChangeScript sceneChanger;
    
    [SerializeField] private GameObject saveText;
    [SerializeField] private QuestManager questManager;

    private string saveFolder => Path.Combine(Application.persistentDataPath, "WayfarerSaves");
    private string SavePath => Path.Combine(saveFolder, "save.json");
    private string DefaultPath => Path.Combine(saveFolder, "defaultSave.json");
    public bool HasSaveFile => File.Exists(SavePath);

    [Header("New Game Defaults")]
    [SerializeField] private string defaultScene = "OverworldProto";
    [SerializeField] private int defaultHealth = 500;
    [SerializeField] private Vector3 defaultPosition;

    private void Start() //Creates default save file on start
    {
        Directory.CreateDirectory(saveFolder);

        SaveData defaultData = new SaveData
        {
            playerHealth = defaultHealth,
            playerPosition = defaultPosition,
            scene = defaultScene,
            activeQuest = new List<QuestProgress>() // Initialize the activeQuest list
        };

        string json = JsonUtility.ToJson(defaultData, true);
        File.WriteAllText(DefaultPath, json);

        Debug.Log("Default save created at: " + DefaultPath);
    }

    private SaveData CapturePlayerData()
    {
        SaveData data = new SaveData();

        data.playerHealth = playerObject.getCurrentHealth();
        data.playerPosition = playerObject.transform.position;
        data.scene = SceneManager.GetActiveScene().name;
        data.activeQuest = questManager.activeQuest; // Capture the active quests from QuestManager

        return data;
    }


    public void SaveGame()
    {
        saveText.SetActive(true);
        Directory.CreateDirectory(saveFolder);

        SaveData data = CapturePlayerData();

        Debug.Log("Saving scene: " + data.scene);
        Debug.Log("Saving position: " + data.playerPosition);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);

        Invoke(nameof(WasteTime), 3f); // Calls DelayedAction after 3 seconds
        saveText.SetActive(false);

        Debug.Log("Saved to: " + SavePath);
    }

    public void LoadGame()
    {
        if (sceneChanger == null)
        {
            sceneChanger = FindAnyObjectByType<SceneChangeScript>();
        }

        if (sceneChanger == null)
        {
            Debug.LogError("SaveController could not find SceneChangeScript.");
            return;
        }

        playerObject = Player.Instance;
        if (!File.Exists(SavePath))
        {
            Debug.Log("No save file found.");
            sceneChanger.ChangeSceneByName("OverWorldProto");
            return;
        }

        //playerObject = Player.Instance;

        if (playerObject == null || sceneChanger == null)
        {
            Debug.LogError("Player or SceneChanger not found!");
            return;
        }

        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        if (data == null)
        {
            Debug.LogError("Could not read save data!");
            return;
        }

        playerObject.setHealth(data.playerHealth);

        questManager.activeQuest = data.activeQuest; // Restore the active quests to QuestManager

        // Load the scene, then restore the saved position
        sceneChanger.LoadSavedScene(data.scene, data.playerPosition);

        Debug.Log("Loading saved position: " + data.playerPosition);
    }

    public void ResetToDefault() //Reset save file
    {
        // Overwrite the working save with the default.
        File.Copy(DefaultPath, SavePath, true);

        LoadGame();
    }

    void WasteTime()
    {
        Debug.Log("Executed save!");
    }
}