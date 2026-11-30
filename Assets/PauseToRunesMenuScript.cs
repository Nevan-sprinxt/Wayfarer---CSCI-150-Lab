using UnityEngine;

public class PauseToRunesMenuScript : MonoBehaviour
{
   
    public GameObject pauseWords;
    public GameObject menuSelect;
    public GameObject runeWords;
    public GameObject runeMenus;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void RuneOn()
    {
        pauseWords.SetActive(false);
        menuSelect.SetActive(false);
        runeWords.SetActive(true);
        runeMenus.SetActive(true);
    }

    public void RuneOff()
    {
        pauseWords.SetActive(true);
        menuSelect.SetActive(true);
        runeWords.SetActive(false);
        runeMenus.SetActive(false);
    }
}

