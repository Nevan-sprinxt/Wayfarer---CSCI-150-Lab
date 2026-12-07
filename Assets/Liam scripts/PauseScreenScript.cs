using UnityEngine;

public class PauseScreenScript : MonoBehaviour
    //Purpose of this script is to activate the pause screen and stop player movement, what it displays depends on the scene
{
    public GameObject pauseScreen;
    //public GameObject equipWords;//currently not used
    //public GameObject equipScreen;//currently not used
    public HeroMoveScript player;
    bool canPause;//Lets us prevent pausing in cutscenes and prevent the player from messing up menus, currently not used
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = Player.Instance.GetComponent<HeroMoveScript>();
        pauseScreen.SetActive(false);
        player.setPaused(false);
        canPause = true;
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Escape)&&canPause)//Pause button and allowed to pause
        if (Input.GetKeyDown(KeyCode.Escape))
            {
            Debug.Log("ESC pressed");   
            //if (pauseScreen.activeSelf&&!equipScreen.activeSelf)//If pause screen is already visable AND we are not in the equip screen
            if (pauseScreen.activeSelf)
            {
                Debug.Log("set false");
                player.setPaused(false);
                pauseScreen.SetActive(false);
            }
            else//Pause screen was off, make sure equip screen is not open
            {
                Debug.Log("set true");
                player.setPaused(true);
                pauseScreen.SetActive(true);
                //equipScreen.SetActive(false);
                //equipWords.SetActive(false);
            }
        }
    }
}
