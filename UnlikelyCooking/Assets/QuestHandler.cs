using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class QuestHandler : MonoBehaviour
{
    public static QuestHandler instance;

    public QuestStep[] questSteps;
    private int currentQuestIndex = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ResetQuests();
        StartQuest();
    }

    public void StartQuest()
    {
        Debug.Log("Quest started: " + questSteps[currentQuestIndex].data.questName);
        currentQuestIndex = questSteps[0].data.questStepIndex;
        questSteps[currentQuestIndex].SetQuestStepActive(true);
    }

    public void IncrementQuest()
    {
        if (currentQuestIndex < questSteps.Length - 1)
        {
            CompleteQuest();
            currentQuestIndex++;
            questSteps[currentQuestIndex].SetQuestStepActive(true);
            Debug.Log("Quest incremented to: " + questSteps[currentQuestIndex].data.questName);
        }
        else
        {
            Debug.Log("No more quests available.");
        }
    }

    public void CompleteQuest()
    {
        Debug.Log("Quest completed: " + questSteps[currentQuestIndex].data.questName);
        questSteps[currentQuestIndex].data.isComplete = true;
    }

    public void ResetQuests()
    {
        foreach (var questStep in questSteps)
        {
            questStep.SetQuestStepActive(false);
            questStep.data.isComplete = false;
        }
    }

}
