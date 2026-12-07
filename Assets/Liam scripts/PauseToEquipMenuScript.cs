using UnityEngine;

public class PauseToEquipMenuScript : MonoBehaviour
{
    public GameObject pauseWords;
    public GameObject menuSelect;
    public GameObject equipWords;
    public GameObject equipMenus;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void EquipOn()
    {
        pauseWords.SetActive(false);
        menuSelect.SetActive(false);
        equipWords.SetActive(true);
        equipMenus.SetActive(true);
    }

    public void EquipOff()
    {
        pauseWords.SetActive(true);
        menuSelect.SetActive(true);
        equipWords.SetActive(false);
        equipMenus.SetActive(false);
    }
}
