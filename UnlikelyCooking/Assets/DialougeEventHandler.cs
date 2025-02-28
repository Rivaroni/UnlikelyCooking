using UnityEngine;
using Yarn.Unity;

public class DialogueEventHandler : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private string defaultDialogueNode;
    [SerializeField] private bool playOnStart = true;
    
    private void Awake()
    {
        if (dialogueRunner == null)
            dialogueRunner = FindObjectOfType<DialogueRunner>();
    }

    private void Start()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.AddCommandHandler<string>("ChangeScene", ChangeScene);
            
            if (playOnStart)
            {
                StartDialogue(defaultDialogueNode);
            }
        }
    }
    
    public void StartDialogue(string nodeName)
    {
        if (!string.IsNullOrEmpty(nodeName) && dialogueRunner != null)
        {
            dialogueRunner.StartDialogue(nodeName);
        }
    }
    
    public void ChangeScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
            return;
        
        if (dialogueRunner != null && dialogueRunner.IsDialogueRunning)
        {
            dialogueRunner.Stop();
        }
        
        if (GameHandler.Instance != null)
        {
            GameHandler.Instance.ChangeScene(GameHandler.Instance.GetScene(sceneName));
        }
    }
}