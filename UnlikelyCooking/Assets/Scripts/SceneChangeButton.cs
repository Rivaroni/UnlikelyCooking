using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
using System.Collections;

[RequireComponent(typeof(Button))]
public class SceneChangeButton : MonoBehaviour
{
    public GameHandler.GameScene targetScene;
    
    private Button button;
    
    private void Awake()
    {
        button = GetComponent<Button>();
    }
    
    private void Start()
    {
        button.onClick.AddListener(OnButtonClick);
    }
    
    private void OnButtonClick()
    {
        DialogueRunner dialogueRunner = FindObjectOfType<DialogueRunner>();
        if (dialogueRunner != null && dialogueRunner.IsDialogueRunning)
        {
            StartCoroutine(SafeStopDialogueAndChangeScene(dialogueRunner));
        }
        else
        {
            ChangeScene();
        }
    }
    
    private IEnumerator SafeStopDialogueAndChangeScene(DialogueRunner dialogueRunner)
    {
        button.interactable = false;
        
        dialogueRunner.Stop();
        
        yield return null;
        
        yield return new WaitForSeconds(0.2f);
        
        ChangeScene();
    }
    
    private void ChangeScene()
    {
        if (GameHandler.Instance != null)
        {
            GameHandler.Instance.ChangeScene(targetScene);
        }
    }
    
    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(OnButtonClick);
    }
}