using UnityEngine;

public class PauseToQuestMenuScript : MonoBehaviour
{
    public GameObject pauseWords;
    public GameObject menuSelect;
    public GameObject questWords;
    public GameObject questMenus;

    public void QuestOn()
    {
        pauseWords.SetActive(false);
        menuSelect.SetActive(false);
        questWords.SetActive(true);
        questMenus.SetActive(true);
    }

    public void QuestOff()
    {
        pauseWords.SetActive(true);
        menuSelect.SetActive(true);
        questWords.SetActive(false);
        questMenus.SetActive(false);
    }
}
