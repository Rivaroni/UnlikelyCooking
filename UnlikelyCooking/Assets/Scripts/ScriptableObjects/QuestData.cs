using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestData", menuName = "Cooking/Quest")]
public class QuestData : ScriptableObject
{
    public string questName;
    [TextAreaAttribute]
    public string questDescription;
    public bool isActive = false;
    public bool isComplete = false;
    public int questStepIndex;
}
