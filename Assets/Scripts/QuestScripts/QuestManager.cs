using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{

    public List<QuestProgress> activeQuest = new();

    public void UpdateObjective(string questID, string objectiveID, int amount)
    {
        QuestProgress quest = activeQuest.Find(q => q.questID == questID);

        if (quest == null || quest.isCompleted)
            return;

        ObjectiveProgress objective = quest.objectives.Find(o => o.objectiveID == objectiveID);

        if (objective == null)
            return;

        objective.currentAmount += amount;

        if (quest.questData == null)
        {
            Debug.LogError($"Quest {quest.questID} has no QuestData assigned.");
            return;
        }

        QuestObjective questObj = System.Array.Find(quest.questData.objectives, q2 => q2.objectiveID == objective.objectiveID);

        if(questObj == null)
        {
            Debug.Log("What");
        }

        if(objective.currentAmount >= questObj.requiredAmount)
        {
            
            objective.setObjCompleted();
            Debug.Log("Objective completed");
        }
        else
        {
            Debug.Log("Objective not complete yet");
        }

        quest.isReadyToTurnIn = quest.objectives.TrueForAll(o => o.getObjCompleted());
    }

    public void UpdateAllQuest(string objectiveID, int amount)
    {
        foreach (QuestProgress quest in activeQuest)
        {
            UpdateObjective(quest.questID, objectiveID, amount);
        }
    }

    public void AddQuest(QuestData questData)
    {
        //Data validation
        if (questData == null)
        return;

        string questID = questData.questID.ToString();

        QuestProgress existingQuest = activeQuest.Find(q => q.questID == questID);
        // Prevent adding the same quest twice.
        if (existingQuest != null)
        {
            //If the quest is not completed or not repeatable, dont let progress be restarted
            if (!existingQuest.isCompleted || !questData.isRepeatable)
                return;

            //If the quest is repeatable and already completed, reset the progress
            existingQuest.questData = questData;
            existingQuest.isCompleted = false;
            existingQuest.isReadyToTurnIn = false;


            //Clear the objectives to be readded with reset progress
            existingQuest.objectives.Clear();

            //For each objective in the quest data
            foreach (QuestObjective obj in questData.objectives)
            {
                //Add a new ObjectiveProgress to the existing quest's objectives list with reset progress
                existingQuest.objectives.Add(new ObjectiveProgress{
                    objectiveID = obj.objectiveID,
                    currentAmount = 0
                });
            }

            return;
        }


        //Make a new instance of QuestProgress and copy the data from the QuestData ScriptableObject passed in;
        QuestProgress newQuest = new QuestProgress
        {
            questData = questData,
            questID = questData.questID.ToString(),
            isReadyToTurnIn = false,
            isCompleted = false,
            objectives = new List<ObjectiveProgress>()
        };

        //Add quest objectives to the new QuestProgress instance
        foreach (QuestObjective objective in questData.objectives)
        {
            newQuest.objectives.Add(new ObjectiveProgress
            {
                objectiveID = objective.objectiveID,
                currentAmount = 0
            });
        }

        activeQuest.Add(newQuest);



    }
}
