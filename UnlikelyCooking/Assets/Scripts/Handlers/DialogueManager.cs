using UnityEngine;
using Yarn.Unity;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    private DialogueRunner dialogueRunner;

    private Dictionary<string, bool> memorySmudgeStates = new Dictionary<string, bool>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            //FindDialogueRunner();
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
        dialogueRunner = null;

        GameObject dialogueObject = GameObject.FindGameObjectWithTag("PDialogue");
        if (dialogueObject != null)
        {
            dialogueRunner = dialogueObject.GetComponent<DialogueRunner>();
            if (dialogueRunner != null)
            {
                RegisterCommands();
                return;
            }
        }

        if (dialogueRunner == null)
        {
            dialogueRunner = FindObjectOfType<DialogueRunner>();
            if (dialogueRunner != null)
            {
                RegisterCommands();
            }
        }
    }

    private void RegisterCommands()
    {
        if (dialogueRunner != null)
        {
            dialogueRunner.AddCommandHandler<string, bool>("SetSmudgeResolved", SetSmudgeResolved);
            dialogueRunner.AddCommandHandler("set_memory_watched", SetMemoryWatched);
            dialogueRunner.AddFunction<bool>("get_memory_watched", GetMemoryWatched);
            Debug.Log("Commands registered");
        }
    }

    public bool GetMemoryWatched()
    {
        return RecipeHandler.Instance.MemoryWatched;
    }

    public void SetMemoryWatched()
    {
        Debug.Log("Memory watched - quest now available");
        RecipeHandler.Instance.MemoryWatched = true;
    }

    public void SetSmudgeResolved(string smudgeId, bool isResolved)
    {
        Debug.Log($"Setting smudge {smudgeId} to {isResolved}");
        memorySmudgeStates[smudgeId] = isResolved;
    }

    public bool IsSmudgeResolved(string smudgeId)
    {
        if (memorySmudgeStates.TryGetValue(smudgeId, out bool resolved))
        {
            return resolved;
        }
        return false;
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
            if(objectType == InteractiveObjectType.StoveKnob)
                return;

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
                if (objectType == InteractiveObjectType.Noodles || objectType == InteractiveObjectType.CornHusk)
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
            case RecipeInteractionType.WatchMemory:
                return "WatchMemory";
            case RecipeInteractionType.MeasuringCupFilledLem:
                return "ErrorMeasuring";
            default:
                return "ErrorGeneric";
        }
    }
}