using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndAndHealthScript : MonoBehaviour
{

   public Player wayfarer;
   public Slime slime;


    public Text playerHPText;
    public Text playerOndText;
    public Text enemyHPText;

    public Text playerMaxHPText;
    public Text playerMaxOndText;
    public Text enemyMaxHPText;

    public GameObject gameOverScreen;
    public GameObject battleWonScreen;


    [SerializeField]
    private PauseInfoScript pauseInfoScript;//We will update the pause menu when we update the UI
    public QuestManager questManager; // Reference to the QuestManager

    void Start()
    {
        StartCoroutine(InitializeUIAsync());

        /*
        //wayfarer = FindAnyObjectByType<Player>(); //Player.Instance;

        //questManager = FindAnyObjectByType<QuestManager>();

        wayfarer = Player.Instance;
        if (wayfarer != null)
        {
            wayfarer.display = this; // Links the persistent Player to this combat scene's UI
        }
        gameOverScreen.SetActive(false);
        battleWonScreen.SetActive(false);
        UpdateUI();
        
        setMaxHero(wayfarer.getMaxHealth().ToString());
        playerHPText.text = wayfarer.getCurrentHealth().ToString();
        playerOndText.text = wayfarer.GetCurrentOnd().ToString();
        setMaxEnemy(slime.getMaxHealth().ToString());
        enemyHPText.text = slime.getCurrentHealth().ToString();
        Debug.Log(playerHPText);
        
        if (slime != null)
        {
            setMaxEnemy(slime.getMaxHealth().ToString());
            enemyHPText.text = slime.getCurrentHealth().ToString();
        }
        */
    }

    private System.Collections.IEnumerator InitializeUIAsync()
    {
        // Wait until Player.Instance is fully initialized in the scene
        while (Player.Instance == null)
        {
            yield return null;
        }

        wayfarer = Player.Instance;
        wayfarer.display = this;

        // Safely validate and clamp health via the Player class
        wayfarer.ValidateHealthOnLoad();

        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        if (battleWonScreen != null) battleWonScreen.SetActive(false);

        UpdateUI();

        if (slime != null)
        {
            setMaxEnemy(slime.getMaxHealth().ToString());
            enemyHPText.text = slime.getCurrentHealth().ToString();
        }
    }

    [ContextMenu("Lower HP")]//Allows you to test without game events
    public void alterHPText()//Placeholder, should take values from dmg calc in the future
    {//dmgCalc can find us thanks to the tag
        wayfarer.takeDamage(20);
        playerHPText.text = wayfarer.getCurrentHealth().ToString();
        if (wayfarer.getCurrentHealth() <= 0)
        {
            gameOver();
        }
    }

    [ContextMenu("Lower enemy HP")]//Allows you to test without game events
    public void alterEnemyHPText()//Placeholder, should take values from dmg calc in the future
    {//dmgCalc can find us thanks to the tag
        slime.takeDamage(20);
        enemyHPText.text = slime.getCurrentHealth().ToString();
        if (slime.getCurrentHealth() <= 0)
        {
            battleWon();
        }
    }

    public void UpdateUI()
    {
        if (wayfarer != null)
        {
            playerHPText.text = wayfarer.getCurrentHealth().ToString();

            // Make sure Max HP comes first, and Max Ond comes second
            setMaxHero(wayfarer.GetMaxHealth().ToString(), wayfarer.GetMaxOnd().ToString());

            playerOndText.text = wayfarer.GetCurrentOnd().ToString();
            playerMaxOndText.text = wayfarer.GetMaxOnd().ToString();

            if (pauseInfoScript != null)
            {
                pauseInfoScript.refresh();
            }
        }
        if (slime != null)
        {
            enemyHPText.text = slime.getCurrentHealth().ToString();
        }
    }

    public void restartBattle()//Not needed
    {//This might be the type of code to go from overworld to combat and vice versa
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void setMaxHero(string HP, string Ond)
    {
        playerMaxHPText.text = HP;
        playerMaxOndText.text = Ond;
    }

    public void setMaxEnemy(string HP)
    {
        enemyMaxHPText.text = HP;
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }

    public void battleWon()
    {
        battleWonScreen.SetActive(true);

        //Later make this more dynamic and also move it to update after enemy death not just when the battle is won, but for now this is fine
        //questManager.UpdateAllQuest("DefSlime", 1); // Update the quest progress for defeating the slime
        Debug.Log("Battle won and objective should get updated");
    }

    void Update()
    {
        if (wayfarer != null)
        {
            playerHPText.text = wayfarer.getCurrentHealth().ToString();

            // Ensure parameters match: (HP, Ond)
            setMaxHero(wayfarer.GetMaxHealth().ToString(), wayfarer.GetMaxOnd().ToString());

            playerOndText.text = wayfarer.GetCurrentOnd().ToString();
            playerMaxOndText.text = wayfarer.GetMaxOnd().ToString();
        }
    }
}
