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

        QuestObjective questObj = System.Array.Find(quest.questData.objectives, q2 => q2.objectiveID == objective.objectiveID);

        if(objective.currentAmount >= questObj.requiredAmount)
        {
            objective.setObjCompleted();
        }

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

        // Prevent adding the same quest twice.
        if (activeQuest.Exists(q => q.questID == questID))
            return;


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
