using UnityEngine;
using UnityEngine.UI;

public class GameStarter : MonoBehaviour
{
    [SerializeField] private SaveController saveController;
    [SerializeField] private SceneChangeScript sceneChanger;

    //private void Start()
    //{
    //    saveController = FindFirstObjectByType<SaveController>();
    //    if (saveController.HasSaveFile)
    //    {
    //        //saveController.LoadGame();
    //    }
    //    else
    //    {
    //        //sceneChanger.ChangeSceneByName("OverworldProto");
    //    }
    //    //sceneChanger = GameObject.FindWithTag("MainSceneChange");
    //    sceneChanger = FindFirstObjectByType<SceneChangeScript>();
    //}

    void Start()
    {
        saveController = FindFirstObjectByType<SaveController>();
        sceneChanger = FindFirstObjectByType<SceneChangeScript>();

        Button button = GetComponent<Button>();
        button.onClick.AddListener(StartGame);
    }

    public void StartGame()
    {
        if (sceneChanger != null)
        {
            saveController.LoadGame();
        }
    }
}
