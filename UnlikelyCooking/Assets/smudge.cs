using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class smudge : MonoBehaviour
{
    [SerializeField] private string smudgeId;
    
    private void Start()
    {
        CheckSmudgeStatus();
    }
    
    private void OnEnable()
    {
        CheckSmudgeStatus();
    }
    
    private void CheckSmudgeStatus()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsSmudgeResolved(smudgeId))
        {
            gameObject.SetActive(false);
            Debug.Log("smudgeID is set to true deactivating game object");
        }
    }
}