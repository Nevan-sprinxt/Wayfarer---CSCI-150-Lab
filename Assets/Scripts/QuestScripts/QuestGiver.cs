using UnityEngine;

public class QuestGiver : MonoBehaviour
{
    [SerializeField] private bool playerInRange;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private QuestData questData;
    [SerializeField] private bool questGivenIsActive;
    [SerializeField] private bool questCompleted;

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
        //If player in not in range or E key is not pressed, exit the method early
        if(!playerInRange || !Input.GetKeyDown(KeyCode.E))
        {
            return;
        }
        
        //Check if questManager and questData are not null before proceeding
        if (questManager == null || questData == null)
        {
            Debug.LogError("QuestManager or QuestData reference is missing. Cannot give or complete quest.");
            return;
        }

        //If quest is not active, check if it has been completed and is repeatable
        if(!questGivenIsActive)
        {
            if(questCompleted && !questData.isRepeatable)
            {
                Debug.Log("Quest has already been completed and is not repeatable. Cannot give again.");
                return;
            }

            GiveQuest(questData);
        }
        //If quest is active, check if it is ready to turn in and not already completed
        else
        {
            QuestProgress progress = questManager.activeQuest.Find(q => q.questID == questData.questID.ToString());
            
            //Check if progress is null before proceeding
            if(progress == null)
            {
                Debug.LogError("Quest progress not found for the active quest. Cannot complete quest.");
                return;
            }

            //If progress says its ready to turn in and not completed, turn in the quest
            if(progress.isReadyToTurnIn && !progress.isCompleted)
            {
                TurnInQuest(questData);
                Debug.Log("Quest completed and marked as completed.");
            }
            else //Quest is not ready to turn in or already completed, log a message
            {
                Debug.Log("Quest progress not complete. Cannot turn in quest yet.");
            }
        }     
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //if (other.CompareTag("Player"))
        //{
            playerInRange = true;
            Debug.Log("Player entered QuestGiver range!");
        //}
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        //if (other.CompareTag("Player"))
        //{
            playerInRange = false;
            Debug.Log("Player left QuestGiver range!");
        //}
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
        questGivenIsActive = true;
        return;
    }

    public void TurnInQuest(QuestData questData)
    {
        if (questManager == null)
        {
            Debug.LogError("QuestManager reference is missing. Cannot complete quest.");
            return;
        }

        QuestProgress progress = questManager.activeQuest.Find(q => q.questID == questData.questID.ToString());

        //Make sure progress is not null before proceeding, also make sure the quest is ready to turn in and not already completed
        if (progress != null && progress.isReadyToTurnIn && !progress.isCompleted)
        {
            //Update QuestGiver
            questCompleted = true;
            questGivenIsActive = false;

            //Update QuestProgress inside QuestManager
            progress.isCompleted = true;
            progress.isReadyToTurnIn = false;
            progress.timesCompleted++; // Increment the timesCompleted counter when the quest is turned in

            Debug.Log(
                $"Quest '{questData.questTitle}' completed " +
                $"{progress.timesCompleted} times.");
            }
        else
        {
            Debug.LogWarning($"Quest '{questData.questTitle}' not found in active quests. Cannot mark as completed.");
        }
    }
}
