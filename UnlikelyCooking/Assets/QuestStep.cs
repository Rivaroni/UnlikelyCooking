using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class QuestStep : MonoBehaviour
{
    [SerializeField] public QuestData data;
    private TextMeshProUGUI questStepText;

    private void Start()
    {
        questStepText = GetComponent<TextMeshProUGUI>();
        questStepText.text = data.questDescription;
    }

    void Update()
    {
        if (data.isActive && !data.isComplete)
        {
            questStepText.color = Color.green;
        }
        else if (data.isComplete)
        {
            questStepText.color = Color.yellow;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void SetQuestStepActive(bool isActive)
    {
        data.isActive = isActive;
        gameObject.SetActive(isActive);
    }
}
