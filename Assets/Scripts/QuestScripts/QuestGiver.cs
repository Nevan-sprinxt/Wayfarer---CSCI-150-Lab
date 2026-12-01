using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [SerializeField] private bool playerInRange;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private QuestData questData;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        questManager = FindAnyObjectByType<QuestManager>();
        if (questManager == null)
        {
            Debug.LogError("QuestManager not found in the scene. Please ensure there is a QuestManager in the scene.");
            return;
        }
        Debug.Log("Quest Giver is ready to give quests.");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (playerInRange && questManager != null)
            {
                GiveQuest(questData);
                return;
            }
            else if (!playerInRange)
            {
                Debug.LogWarning("Player is not in range to receive the quest.");
            }
            else
            {
                Debug.LogError("QuestManager is not assigned. Cannot give quest.");
            }
            Debug.LogWarning("QuestGiver is not ready to give quests. Ensure the player is in range and the QuestManager is assigned.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player entered QuestGiver range!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Player left QuestGiver range!");
        }
    }

    public void GiveQuest(QuestData questData)
    {
        if(questManager == null)
        {
            Debug.LogError("QuestManager reference is missing. Cannot give quest.");
            return;
        }
        //Duplicate quest check handled in QuestManager.AddQuest method, so no need to check here.
        questManager.AddQuest(questData);
        Debug.Log($"Quest '{questData.questTitle}' has been given to the player.");
        return;
    }
}
