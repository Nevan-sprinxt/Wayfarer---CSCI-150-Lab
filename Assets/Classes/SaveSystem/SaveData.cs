using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public int version = 1;
    public int playerHealth;
    public Vector3 playerPosition;
    public string scene = "OverworldProto";
    public List<QuestProgress> activeQuest = new();
}
