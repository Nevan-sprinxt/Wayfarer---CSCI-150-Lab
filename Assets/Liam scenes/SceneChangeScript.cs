using UnityEngine;
using System.Collections;

//Include this for scene changes to be possible
using UnityEngine.SceneManagement;

public class SceneChangeScript : MonoBehaviour
{
    [SerializeField] private string startingScene = "TitleScreenProto";

    public bool isChangingScene;

    private Scene persistentScene;

    public string lastScene;//For banishing enemies

    private void Awake()
    {
        persistentScene = gameObject.scene;
        Debug.Log("Awake");
        Debug.Log(persistentScene);
    }

    private void Start()
    {
        ChangeSceneByName(startingScene);
        //persistentScene = gameObject.scene;
        Debug.Log("Start");
        Debug.Log(persistentScene);
    }
    

    public void ChangeSceneByName(string sceneName)
    {
        lastScene = SceneManager.GetActiveScene().name;
        StartCoroutine(ChangeScene(sceneName, null));
    }

    public void LoadSavedScene(string sceneName, Vector3 savedPosition)
    {
        lastScene = SceneManager.GetActiveScene().name;
        StartCoroutine(ChangeScene(sceneName, savedPosition));
    }

    private IEnumerator ChangeScene(string sceneName, Vector3? savedPosition)
    {
        if (isChangingScene)
        {
            yield break;
        }

        isChangingScene = true;

        try
        {
            Scene previousScene = SceneManager.GetActiveScene();
            lastScene = SceneManager.GetActiveScene().name;

            // Check whether the scene is already loaded
            Scene newScene = SceneManager.GetSceneByName(sceneName);

            if (!newScene.IsValid() || !newScene.isLoaded)
            {
                yield return SceneManager.LoadSceneAsync(
                    sceneName,
                    LoadSceneMode.Additive
                );

                newScene = SceneManager.GetSceneByName(sceneName);
            }

            if (!newScene.IsValid() || !newScene.isLoaded)
            {
                Debug.LogError("Could not load scene: " + sceneName);
                isChangingScene = false;
                yield break;
            }

            SceneManager.SetActiveScene(newScene);

            Debug.Log(
                $"SceneChanger: {GetEntityId()}\n" +
                $"Previous: {previousScene.name}\n" +
                $"Persistent: {persistentScene.name}\n" +
                $"New: {newScene.name}\n" +
                $"Previous valid: {previousScene.IsValid()}\n" +
                $"Previous loaded: {previousScene.isLoaded}"
            );

            // Unload previous gameplay scene
            if (previousScene.IsValid() &&
                previousScene.isLoaded &&
                previousScene != persistentScene &&
                previousScene != newScene)
            {
                Debug.Log("Unloading: " + previousScene.name);

                yield return SceneManager.UnloadSceneAsync(previousScene);

                Debug.Log("Finished unloading: " + previousScene.name);
            }
            else
            {
                Debug.LogWarning("Skipped unloading: " + previousScene.name);
            }

            // Loading a save: use the saved position
            if (savedPosition.HasValue)
            {
                if (Player.Instance != null)
                {
                    Player.Instance.transform.position = savedPosition.Value;
                }
                else
                {
                    Debug.LogWarning("Cannot restore position: Player.Instance is null.");
                }
            }
            // Normal transition: use the scene's spawn point
            else
            {
                foreach (GameObject spawn in GameObject.FindGameObjectsWithTag("Player Spawn Point"))
                {
                    if (spawn.scene == newScene)
                    {
                        if (Player.Instance != null)
                        {
                            Player.Instance.transform.position = spawn.transform.position;
                        }

                        break;
                    }
                }
            }
        }
        finally
        {
            isChangingScene = false;
        }

        //// Unload previous gameplay scene
        //if (previousScene.IsValid() &&
        //    previousScene.isLoaded &&
        //    previousScene != persistentScene &&
        //    previousScene != newScene)
        //{
        //    yield return SceneManager.UnloadSceneAsync(previousScene);
        //}
    }
}