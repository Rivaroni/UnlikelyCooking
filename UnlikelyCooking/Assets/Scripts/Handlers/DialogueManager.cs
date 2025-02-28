using UnityEngine;
using Yarn.Unity;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    
    private DialogueRunner dialogueRunner;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            FindDialogueRunner();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindDialogueRunner();
    }

    private void FindDialogueRunner()
    {
        GameObject dialogueObject = GameObject.FindGameObjectWithTag("PDialogue");
        
        if (dialogueObject != null)
        {
            dialogueRunner = dialogueObject.GetComponent<DialogueRunner>();
            if (dialogueRunner != null)
            {
                return;
            }
        }
        
        dialogueRunner = FindObjectOfType<DialogueRunner>();
    }
    
    public void PlayErrorDialogue(RecipeInteractionType interactionType, InteractiveObjectType objectType)
    {
        if (dialogueRunner == null)
        {
            FindDialogueRunner();
            if (dialogueRunner == null)
            {
                Debug.LogWarning("No DialogueRunner available");
                return;
            }
        }
        
        if (!dialogueRunner.IsDialogueRunning)
        {
            string nodeName = GetErrorDialogueNode(interactionType, objectType);
            if (!string.IsNullOrEmpty(nodeName))
            {
                dialogueRunner.StartDialogue(nodeName);
            }
        }
    }
    
    private string GetErrorDialogueNode(RecipeInteractionType interactionType, InteractiveObjectType objectType)
    {
        switch (interactionType)
        {
            case RecipeInteractionType.PlaceInContainer:
                if(objectType == InteractiveObjectType.Noodles || objectType == InteractiveObjectType.CornHusk)
                    return "ErrorRamenPlacement";
                return "ErrorContainerPlacement";
            case RecipeInteractionType.Scissors:
                return "ErrorScissors";
            case RecipeInteractionType.Knife:
                return "ErrorKnife";
            case RecipeInteractionType.Tongs:
                return "ErrorTongs";
            case RecipeInteractionType.MustOpen:
                return "ErrorCut";
            case RecipeInteractionType.Spread:
                return "ErrorSpread";
            case RecipeInteractionType.DoneSpreading:
                return "DoneSpread";
            default:
                return "ErrorGeneric";
        }
    }
}