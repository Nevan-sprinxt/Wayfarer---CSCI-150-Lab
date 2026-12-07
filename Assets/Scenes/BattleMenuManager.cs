//using NUnit.Framework.Constraints;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BattleMenuManager : MonoBehaviour
{
    private enum CombatState { START, PLAYERTURN, ENEMYTURN, DAMAGESTEP, WON, LOST }
    public SceneChangeScript change;

    [Header("Combat State")]
    [SerializeField] private CombatState state;
    [SerializeField] private Enemy activeEnemy;

    [Header("Settings Menu")]
    [SerializeField] private GameObject settingsMenu; // Need Settings panel + object

    [Header("Menu Panels")]
    [SerializeField] private GameObject combatMenu;       // Actions, Abilities, Items, Flee
    [SerializeField] private GameObject abilitiesSubmenu; // 4 ability choices
    [SerializeField] private GameObject actionsSubmenu;        // Attack, Defend
    [SerializeField] private GameObject itemsSubmenu;          // Inventory List Panel

    /*[Header("Combat Data")]
    [SerializeField] private string[] abilityNames = { "Ability1", "Ability2", "Ability3", "Ability4" };*/
    [Header("Ability Submenu UI")]
    [SerializeField] private AbilitySlotUI[] slotUIs = new AbilitySlotUI[4]; // 4 role slots (Attack, Defense, Utility, Ultimate)

    [Header("Combat Log")]
    [SerializeField] private TextMeshProUGUI combatLogText;    // Text UI for log messages
    [SerializeField] private int maxLogLines = 5;              // Max lines to keep in log
    private Queue<string> logQueue = new Queue<string>();

    [Header("Items Inventory")]
    [SerializeField] private Transform itemButtonContainer;    // Content transform of ScrollView
    [SerializeField] private GameObject itemButtonPrefab;      // Prefab button for inventory items
    [SerializeField] private List<string> playerInventory = new List<string> { "Ugly Stick", "Nice Stick", "Subpar Stick", "Premium Stick" }; // Temporary, for testing

    [Header("Player Reference")]
    [SerializeField] private Player player; // Assign your Player GameObject in the Inspector

    [Header("UI Reference")]
    [SerializeField] private EndAndHealthScript endAndHealthScript;

    [Header("Combat Buffs")]
    [SerializeField] private double defenseMultiplier = 1.50; // 1.50x defense boost
    private int originalDefense = 0;
    private bool isPlayerDefending = false;
    private bool isEnemyDefending = false;

    private Player smackThePlayer()
    {
        // If already assigned, return it immediately
        if (player != null) return player;

        // Try searching the scene
        player = FindAnyObjectByType<Player>();

        // If still null, try the singleton fallback
        if (player == null)
        {
            player = Player.Instance;
        }

        // Final safety log if everything failed
        if (player == null)
        {
            Debug.LogError("BattleMenuManager: 'player' reference is still NULL! Smack em the hell awake.");
        }

        return player;
    }

    void Awake()
    {
        Debug.Log("BattleMenuManager: Awake() executed.");

        // Automatically find the player in the new scene if unassigned
        if (player == null)
        {
            player = FindAnyObjectByType<Player>(); //Player.Instance;
            if (player == null)
            {
                Debug.LogError("BattleMenuManager: 'player' could not be found in the scene!");
            }
        }

        // Automatically find the active enemy in the new scene if unassigned
        /*if (activeEnemy == null)
        {
            activeEnemy = FindAnyObjectByType<Enemy>();
            if (activeEnemy == null)
            {
                Debug.LogWarning("BattleMenuManager: 'activeEnemy' could not be found automatically. Ensure an Enemy is present.");
            }
        }*/
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("BattleMenuManager: Start() executed.");
        player = Player.Instance;
        state = CombatState.START;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        Debug.Log("BattleMenuManager: SetupBattle() coroutine started.");
        yield return new WaitForSeconds(1f);
        UpdateCombatLog("The enemy has appeared! Quick, respond to the threat!");

        state = CombatState.PLAYERTURN;
        PlayerTurn();
    }

    public void PlayerTurn()
    {
        state = CombatState.PLAYERTURN;
        Debug.Log("BattleMenuManager: PlayerTurn() started.");

        // Trigger Ond regeneration at the very beginning of the player's turn
        if (player != null)
        {
            player.RegenerateOnd();
        }

        OpenCombatMenu();

        // Update any UI health/energy bars if necessary
        if (endAndHealthScript != null)
        {
            endAndHealthScript.UpdateUI();
        }
    }

    private void OpenSettingsMenu()
    {
        Debug.Log("BattleMenuManager: OpenSettingsMenu() called.");
        combatMenu.SetActive(false);
        abilitiesSubmenu.SetActive(false);
        actionsSubmenu.SetActive(false);
        itemsSubmenu.SetActive(false);

        if (settingsMenu != null)
        {
            settingsMenu.SetActive(true);
            Debug.Log("BattleMenuManager: Settings menu successfully activated.");
        }
    }

    public void OpenCombatMenu()
    {
        Debug.Log("BattleMenuManager: OpenCombatMenu() called.");
        CloseAllSubmenus(); 
        if (combatMenu != null) combatMenu.SetActive(true);
    }

    public void OpenAbilitiesSubmenu()
    {
        Debug.Log("BattleMenuManager: OpenAbilitiesSubmenu() called.");
        if (state != CombatState.PLAYERTURN)
        {
            Debug.LogWarning("BattleMenuManager: Ignored OpenAbilitiesSubmenu - not player's turn.");
            return;
        }
        CloseAllSubmenus(); 
        if (abilitiesSubmenu != null) abilitiesSubmenu.SetActive(true);
        // Dynamically refresh the ability buttons/labels based on current weapon/unarmed loadout
        RefreshAbilityMenu();
    }

    public void RefreshAbilityMenu()
    {
        if (player == null) return;

        Ability[] currentLoadout = player.GetCurrentAbilityLoadout();

        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (slotUIs[i] != null)
            {
                Ability activeAbility = (i < currentLoadout.Length) ? currentLoadout[i] : null;
                slotUIs[i].SetupSlot(activeAbility);
            }
        }
    }

    public void OpenActionsSubmenu()
    {
        Debug.Log("BattleMenuManager: OpenActionsSubmenu() called.");
        if (state != CombatState.PLAYERTURN)
        {
            Debug.LogWarning("BattleMenuManager: Ignored OpenActionsSubmenu - not player's turn.");
            return;
        }
        CloseAllSubmenus(); 
        if (actionsSubmenu != null) actionsSubmenu.SetActive(true);
    }

    public void OpenItemsSubmenu()
    {
        Debug.Log("BattleMenuManager: OpenItemsSubmenu() called.");
        if (state != CombatState.PLAYERTURN)
        {
            Debug.LogWarning("BattleMenuManager: Ignored OpenItemsSubmenu - not player's turn.");
            return;
        }
        CloseAllSubmenus(); 
        if (itemsSubmenu != null) itemsSubmenu.SetActive(true);
        PopulateInventoryUI();
    }

    public void OnAttackSelected()
    {
        Debug.Log("BattleMenuManager: OnAttackSelected() called.");
        if (state != CombatState.PLAYERTURN) return;

        smackThePlayer();

        if (activeEnemy == null)
        {
            activeEnemy = FindAnyObjectByType<Enemy>();
            Debug.LogError("BattleMenuManager: 'activeEnemy' was set!");
            if (activeEnemy == null)
            {
                Debug.LogError("BattleMenuManager: 'activeEnemy' reference is NULL!");
                return;
            }
            //Debug.LogError("BattleMenuManager: 'activeEnemy' reference is NULL! Assign an Enemy in the Inspector or runtime setup.");
            //return;
        }

        // 1. Fetch stats for the calculation
        int initiatorAtk = player.getAttack();
        Debug.LogError("BattleMenuManager: 'player' attack got!");
        int targetDef = activeEnemy.getDefense();
        Debug.LogError("BattleMenuManager: 'activeEnemy' defense got!");

        // Apply enemy defense multiplier if they are defending (1.50x)
        if (isEnemyDefending)
        {
            targetDef = Mathf.RoundToInt(targetDef * (float)defenseMultiplier);
            UpdateCombatLog("The enemy braced and boosted their defense!");
        }

        // 2. Roll for critical hit using the player's critRate
        bool rollCrit = UnityEngine.Random.value <= player.getCritRate(); // Checks if Random (Ranges from 0.0 to 1.0) is less than or equal to Crit Rate. Sets true if it is.
        int finalDamage = 0;

        if (rollCrit)
        {
            UpdateCombatLog("Critical Hit!");
            // Critical hit calculation: (Attack - Defense) * critDamage
            finalDamage = critDmgCalc(initiatorAtk, targetDef, player.getCritDamage());
        }
        else
        {
            // Standard damage calculation: Attack - Defense
            finalDamage = dmgCalc(initiatorAtk, targetDef);
        }

        // 3. Apply the damage using Entity's takeDamage() method
        activeEnemy.takeDamage(finalDamage);

        //endAndHealthScript.UpdateUI();

        if (endAndHealthScript != null)
        {
            endAndHealthScript.UpdateUI();
        }
        else
        {
            Debug.LogWarning("BattleMenuManager: 'endAndHealthScript' is unassigned!");
        }

        // 4. Log results and update combat UI text
        //UpdateCombatLog($"Player attacked enemy for {finalDamage} damage! Enemy HP: {activeEnemy.getCurrentHealth()}");

        // 5. Check if the enemy has been defeated
        if (activeEnemy.getCurrentHealth() <= 0)
        {
            state = CombatState.WON;
            UpdateCombatLog("You have defeated the enemy!");
            if (endAndHealthScript != null)
            {
                endAndHealthScript.battleWon(); 
            }
            CloseAllSubmenus();
            return;
        }

        if (player.GetEquippedWeapon() == null)
        {
            // Unarmed attack log
            UpdateCombatLog($"You hit the enemy with your bare hands! Punching armor hurts your hand... (Dealt {finalDamage} damage)");
        }
        else
        {
            // Weapon attack log
            string weaponName = player.GetEquippedWeapon().name;
            UpdateCombatLog($"You strike the enemy with your {weaponName} dealing {finalDamage} damage! Enemy HP: {activeEnemy.getCurrentHealth()}");
        }
        // Should also proceed to combat turn resolution
        StartCoroutine(ProcessEnemyTurnAfterAction());
        Debug.LogError("BattleMenuManager: 'Enemy Turn' start!");
    }

    private int dmgCalc(int initiatorAtk, int targetDef)
    {
        // Adjusted attack with a damage floor of 0 so defense doesn't heal[cite: 3, 4]
        int adjustedAtk = Mathf.Max(0, initiatorAtk - targetDef);
        return adjustedAtk;
    }

    private int critDmgCalc(int initiatorAtk, int targetDef, double critDamageMultiplier)
    {
        int adjustedAtk = Mathf.Max(0, initiatorAtk - targetDef); 
        return Mathf.RoundToInt((float)(adjustedAtk * critDamageMultiplier)); 
    }

    public void OnDefendSelected()
    {
        Debug.Log("BattleMenuManager: OnDefendSelected() called.");
        if (state != CombatState.PLAYERTURN) return;

        smackThePlayer();

        if (player != null)
        {
            // Store original defense if not already defending, then apply multiplier
            originalDefense = player.getDefense();
            int boostedDefense = Mathf.RoundToInt(originalDefense * (float)defenseMultiplier);

            // Note: You can add a temporary modifier method in Player/Entity, or handle it here
            isPlayerDefending = true;

            UpdateCombatLog($"Player braced and chose Defend! Defense boosted by {defenseMultiplier}x (to {boostedDefense}).");
        }
        else
        {
            Debug.LogError("BattleMenuManager: 'player' reference is still NULL during Defend!");
            UpdateCombatLog("Player braced and chose Defend! Defense not boosted.");
        }
        // Add defense state logic 
        // Should proceed to combat turn resolution
        StartCoroutine(ProcessEnemyTurnAfterAction());
    }

    // This handles all 4 abilities using an index (0, 1, 2, or 3)
    public void OnAbilitySelected(int abilityIndex)
    {
        Debug.Log($"BattleMenuManager: OnAbilitySelected() called with index {abilityIndex}.");
        if (state != CombatState.PLAYERTURN) return;

        smackThePlayer();

        if (activeEnemy == null)
        {
            activeEnemy = FindAnyObjectByType<Enemy>();
            if (activeEnemy == null)
            {
                Debug.LogError("BattleMenuManager: 'activeEnemy' reference is NULL during ability selection!");
                return;
            }
        }

        // 1. Attempt to cast the ability through the player's economy system (checks and deducts Ond)
        bool castSuccess = player.TryCastAbility(abilityIndex, activeEnemy);

        if (!castSuccess)
        {
            // If casting failed (e.g. not enough Ond), return without doing anything
            return;
        }

        // 2. Fetch the casted ability for combat log messaging
        Ability castedAbility = player.GetActiveAbility(abilityIndex);
        string abilityTitle = castedAbility != null ? castedAbility.abilityName : $"Ability {abilityIndex + 1}";

        UpdateCombatLog($"Player unleashed {abilityTitle}!");

        // 3. Update UI displays (Health / Ond)
        if (endAndHealthScript != null)
        {
            endAndHealthScript.UpdateUI();
        }

        // 4. Check if the ability defeated the enemy
        if (activeEnemy.getCurrentHealth() <= 0)
        {
            state = CombatState.WON;
            UpdateCombatLog("You have defeated the enemy with your ability!");
            if (endAndHealthScript != null)
            {
                endAndHealthScript.battleWon();
            }
            CloseAllSubmenus();
            return;
        }

        // 5. Return to the main combat menu instead of ending the turn!
        // This lets the player choose another action, attack, or cast another spell if they have the Ond.
        OpenCombatMenu();
    }

    public void OnFleeButtonClicked()
    {
        Debug.Log("BattleMenuManager: OnFleeButtonClicked() called.");
        if (state != CombatState.PLAYERTURN) return;

        smackThePlayer();

        if (activeEnemy != null && activeEnemy.getIsBoss())
        {
            UpdateCombatLog("You cannot flee from a boss!");
            return;
        }

        // 1-in-3 chance to escape (33% / 0.33)
        bool escapeSuccess = UnityEngine.Random.value <= 0.33f;

        if (escapeSuccess)
        {
            UpdateCombatLog("Player successfully escaped from battle!");
            state = CombatState.WON; // Or handle your scene transition/combat exit here
            CloseAllSubmenus();
            change.ChangeSceneByName("OverworldProto");
            Debug.LogError("Change fail");
        }
        else
        {
            UpdateCombatLog("Player rolled a d20 and failed the flee check!"); // Add random chance check, discuss what that chance should be
            // Proceed to enemy turn since the flee action failed
            StartCoroutine(ProcessEnemyTurnAfterAction());
        }
    }

    private void PopulateInventoryUI()
    {
        smackThePlayer();
        Debug.Log("BattleMenuManager: PopulateInventoryUI() called.");
        if (itemButtonContainer == null || itemButtonPrefab == null)
        {
            Debug.LogError("BattleMenuManager: ItemButtonContainer or ItemButtonPrefab is unassigned!");
            return;
        }
        // Clear out old buttons if reloading inventory
        foreach (Transform child in itemButtonContainer)
        {
            Destroy(child.gameObject);
        }

        // Instantiate a button for each item in the player's inventory
        foreach (string itemName in playerInventory)
        {
            GameObject itemButtonObj = Instantiate(itemButtonPrefab, itemButtonContainer);
            TextMeshProUGUI buttonText = itemButtonObj.GetComponentInChildren<TextMeshProUGUI>();

            if (buttonText != null)
            {
                buttonText.text = itemName;
            }

            // Add click listener dynamically
            UnityEngine.UI.Button btn = itemButtonObj.GetComponent<UnityEngine.UI.Button>();
            string capturedItemName = itemName; // Prevent closure issues
            btn.onClick.AddListener(() => UseItem(capturedItemName));
        }
    }


    private void UseItem(string itemName)
    {
        smackThePlayer();
        Debug.Log($"BattleMenuManager: UseItem() called for item: {itemName}");
        if (state != CombatState.PLAYERTURN) return;

        UpdateCombatLog($"Player used item: {itemName}!");
        endAndHealthScript.UpdateUI();
        playerInventory.Remove(itemName); // Remove item from inventory
        OpenCombatMenu();
    }

    private IEnumerator ProcessEnemyTurnAfterAction()
    {
        Debug.Log("BattleMenuManager: ProcessEnemyTurnAfterAction() started.");

        if (activeEnemy == null) // Safety check for null reference
        {
            Debug.LogError("BattleMenuManager: 'activeEnemy' is null! Please assign an Enemy object in the Inspector.");
            yield break;
        }

        CloseAllSubmenus();
        state = CombatState.ENEMYTURN;

        isEnemyDefending = false;

        yield return new WaitForSeconds(1.15f);

        string[] patterns = { "Aggressive", "Defensive" };
        string enemyPattern = patterns[UnityEngine.Random.Range(0, patterns.Length)];

        //TODO: Calculate damage using player.getDefense(), checking if defending, which then factors in the multiplier
        // 1. Enemy "Free Action" / Pattern Phase
        //string enemyPattern = activeEnemy.getAttackPattern();
        UpdateCombatLog($"Enemy adopts a '{enemyPattern}' stance, preparing its move...");
        yield return new WaitForSeconds(1.15f);

        // 2. Handle behavior based on the chosen pattern
        if (enemyPattern == "Defensive")
        {
            // Enemy takes a defensive stance, boosting its defense/bracing for the next round
            isEnemyDefending = true;
            UpdateCombatLog("The enemy is bracing for an attack, reducing incoming damage!");
        }
        else
        {
            // Aggressive Pattern: Standard Attack Execution
            int enemyAtk = activeEnemy.getAttack();
            int playerDef = player.getDefense();

            // Apply player's defense multiplier if they chose Defend (1.50x)
            if (isPlayerDefending)
            {
                smackThePlayer();
                playerDef = Mathf.RoundToInt(playerDef * (float)defenseMultiplier);
                UpdateCombatLog("The player bolsters his defense!");
            }

            // Roll for enemy critical hit
            bool rollCrit = UnityEngine.Random.value <= activeEnemy.getCritRate();
            int finalDamage = 0;

            if (rollCrit)
            {
                UpdateCombatLog("The enemy lands a critical strike!");
                finalDamage = critDmgCalc(enemyAtk, playerDef, activeEnemy.getCritDamage());
            }
            else
            {
                finalDamage = dmgCalc(enemyAtk, playerDef);
            }

            // Apply damage to player via Entity.takeDamage()
            int healthBefore = player.getCurrentHealth();
            player.takeDamage(finalDamage);
            int healthAfter = player.getCurrentHealth();
            int actualDamageToHealth = healthBefore - healthAfter;
            if (actualDamageToHealth > 0)
            {
                UpdateCombatLog($"Enemy hits player for {finalDamage} damage! Player HP: {healthAfter}");
            }
            else
            {
                UpdateCombatLog($"Enemy attack of {finalDamage} damage was completely absorbed by the shield! Player HP: {healthAfter}");
            }
        }

        // Reset player defense buff for the next round
        isPlayerDefending = false;

        endAndHealthScript.UpdateUI();

        // 4. Check win/loss state
        if (player.getCurrentHealth() <= 0)
        {
            state = CombatState.LOST;
            UpdateCombatLog("Player has been defeated...");
            if (endAndHealthScript != null)
            {
                endAndHealthScript.gameOver(); 
            }
            yield break;
        }

        yield return new WaitForSeconds(2f);

        state = CombatState.PLAYERTURN;
        PlayerTurn();
    }

    private void CloseAllSubmenus()
    {
        Debug.Log("BattleMenuManager: CloseAllSubmenus() called.");
        if (combatMenu) combatMenu.SetActive(false);
        if (abilitiesSubmenu) abilitiesSubmenu.SetActive(false);
        if (actionsSubmenu) actionsSubmenu.SetActive(false);
        if (itemsSubmenu) itemsSubmenu.SetActive(false);
        if (settingsMenu) settingsMenu.SetActive(false);
    }

    public void UpdateCombatLog(string message)
    {
        Debug.Log($"[Combat Log]: {message}");
        if (logQueue.Count >= maxLogLines)
        {
            logQueue.Dequeue(); // Remove the oldest message
        }

        logQueue.Enqueue(message);

        if (combatLogText != null)
        {
            combatLogText.text = string.Join("\n", logQueue);
        }
    }



    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (combatMenu != null && combatMenu.activeSelf)
            {
                OpenSettingsMenu();
            } else
            {
                OpenCombatMenu();
            }
        }
    }
}
