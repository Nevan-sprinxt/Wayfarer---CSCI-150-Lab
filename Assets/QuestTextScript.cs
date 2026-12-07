using UnityEngine;
using UnityEngine.UI;

public class QuestTextScript : MonoBehaviour
{
    //public Player wayfarer;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private QuestData questData;

    public Text QuestName;
    public Text QuestDesc;
    public bool complete;

    public GameObject done;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        done.SetActive(false);
        questManager = FindAnyObjectByType<QuestManager>();
        if (questManager == null)
        {
            Debug.LogError("QuestManager not found in the scene. Please ensure there is a QuestManager in the scene.");
            return;
        }
        //wayfarer = Player.Instance;
        QuestName.text = questData.questTitle;
        QuestDesc.text = questData.questDescription;
    }

    void Update()
    {
        questManager = FindAnyObjectByType<QuestManager>();
        QuestProgress progress = questManager.activeQuest.Find(q => q.questID == questData.questID.ToString());
        if (progress.isCompleted)
        {
            complete = true;
            done.SetActive(true);
        }
        QuestName.text = questData.questTitle;
        QuestDesc.text = questData.questDescription;
    }
}
