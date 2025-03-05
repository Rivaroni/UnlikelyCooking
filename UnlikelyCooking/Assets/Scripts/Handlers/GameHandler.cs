using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

public class GameHandler : MonoBehaviour
{
    public event Action<float> OnSpecialEvent;
    public event Action OnCompletionEvent;
    public DialogueRunner dialogueRunner;
    public PlayerHandler playerHandler;
    public static GameHandler Instance { get; private set; }

    public enum GameScene
    {
        MainMenu,
        Level1, 
        Memory1,
        CookbookFound,
        Level2,
        Level3,
        GameOver,
        Credits,
        Memory2,
        Memory3,
        Level4,
        Level5,
    }

    private readonly Dictionary<GameScene, string> sceneNames = new Dictionary<GameScene, string>()
    {
        { GameScene.MainMenu, "MainMenu" },
        { GameScene.Level1, "RamenQuestScene" },
        { GameScene.CookbookFound, "FindCookbookScene" },
        { GameScene.Memory1, "KbbqMemory"},
        { GameScene.Level2, "KbbqScene" },
        { GameScene.Level3, "TamalesScene" },
        { GameScene.GameOver, "GameOver" },
        { GameScene.Credits, "Credits" },
        { GameScene.Memory2, "TamalesMemory" },
        { GameScene.Level4, "CocktailScene" },
        { GameScene.Memory3, "CocktailMemory" },
        { GameScene.Level5, "FancyRamenScene" },
    };

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver
    }

    public GameState CurrentGameState { get; private set; } = GameState.MainMenu;
    public GameScene CurrentScene { get; private set; }

    private FadeOverlay fadeOverlay;
    private RecipeHandler recipeHandler;
    [SerializeField] private string questID;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            CurrentScene = GetCurrentSceneAsEnum();
            fadeOverlay = FindObjectOfType<FadeOverlay>();
            recipeHandler = FindObjectOfType<RecipeHandler>();

            recipeHandler.StartRecipe(questID);

            dialogueRunner.AddCommandHandler<string>("change_scene", ChangeSceneFromString);
            dialogueRunner.AddCommandHandler<float>("fadeIn", FadeIn);
            dialogueRunner.AddCommandHandler<float>("fadeOut", FadeOut);
            dialogueRunner.AddCommandHandler<float>("comeIn", TriggerEverythingComeIn);
  
            SceneManager.activeSceneChanged += ChangedActiveScene;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            CompletionEvent();
        }
    }

    public void ResetMemoryRequirement()
    {
        RecipeHandler.Instance.requiresMemoryBeforeStart = false;
    }

    private void ChangedActiveScene(Scene current, Scene next)
    {
        playerHandler = FindObjectOfType<PlayerHandler>();
        FindDialogueRunner();
        dialogueRunner.AddCommandHandler<string>("changeScene", ChangeSceneFromString);
        dialogueRunner.AddCommandHandler("resetMemory", ResetMemoryRequirement);
        CurrentScene = GetCurrentSceneAsEnum();
        string currentSceneName = SceneManager.GetActiveScene().name;
        recipeHandler.StartRecipe(currentSceneName);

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

    public void StartNewGame()
    {
        ChangeScene(GameScene.Level1);
    }

    public void TransitionToMemory(GameScene sceneEnum)
    {
        ChangeSceneFromString(sceneNames[sceneEnum]);
    }

public void ChangeSceneFromString(string scene)
{
    StartCoroutine(FadeAndChangeScene(scene));
}

    private void FadeAndChangeSceneEnum(GameScene scene)
    {
        StartCoroutine(FadeAndChangeScene(sceneNames[scene]));
    }

private IEnumerator FadeAndChangeScene(string scene)
{
    fadeOverlay = FindObjectOfType<FadeOverlay>();
    if (fadeOverlay != null)
    {
        yield return fadeOverlay.FadeIn(2f);
    }

    foreach (var item in sceneNames)
    {
        if (item.Value == scene)
        {
            recipeHandler.StartRecipe(scene);
            ChangeScene(item.Key);
            break;
        }
    }

    yield return null;
}

    public void ChangeScene(GameScene targetScene)
    {
        if (sceneNames.TryGetValue(targetScene, out string sceneName))
        {
            SceneManager.LoadScene(sceneName);
            CurrentScene = targetScene;
            
            UpdateGameState(targetScene);
        }
        else
        {
            Debug.LogError($"Scene {targetScene} not found in dictionary!");
        }
    }

    public GameScene GetScene(string sceneName)
    {
        foreach (var pair in sceneNames)
        {
            if (pair.Value == sceneName)
            {
                return pair.Key;
            }
        }
        
        Debug.LogError($"Scene name '{sceneName}' not found in dictionary!");
        return GameScene.MainMenu;
    }

    private void UpdateGameState(GameScene scene)
    {
        switch (scene)
        {
            case GameScene.MainMenu:
                SetGameState(GameState.MainMenu);
                break;
            case GameScene.GameOver:
                SetGameState(GameState.GameOver);
                break;
            case GameScene.Level1:
            case GameScene.Level2:
            case GameScene.Level3:
            case GameScene.Memory1:
                SetGameState(GameState.Playing);
                break;
            default:
                break;
        }
    }

    public void SetGameState(GameState newState)
    {
        GameState previousState = CurrentGameState;
        CurrentGameState = newState;
        
        OnGameStateChanged(previousState, newState);
    }

    private void OnGameStateChanged(GameState previousState, GameState newState)
    {
        if (newState == GameState.Paused)
        {
            Time.timeScale = 0f;
        }
        else if (previousState == GameState.Paused)
        {
            Time.timeScale = 1f;
        }
    }

    public void TogglePause()
    {
        if (CurrentGameState == GameState.Playing)
        {
            SetGameState(GameState.Paused);
        }
        else if (CurrentGameState == GameState.Paused)
        {
            SetGameState(GameState.Playing);
        }
    }

    private GameScene GetCurrentSceneAsEnum()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        
        foreach (var pair in sceneNames)
        {
            if (pair.Value == currentSceneName)
            {
                return pair.Key;
            }
        }
        
        return GameScene.MainMenu;
    }

    public void RestartCurrentLevel()
    {
        string currentSceneName = "";
        if (sceneNames.TryGetValue(CurrentScene, out currentSceneName))
        {
            if (recipeHandler != null)
            {
                Debug.Log($"[GameHandler] Resetting recipe for scene: {currentSceneName}");
                recipeHandler.StartRecipe(currentSceneName);
            }
        }

        ChangeScene(CurrentScene);
    }
    
    public void GoToNextLevel()
    {
        switch (CurrentScene)
        {
            case GameScene.Level1:
                FadeAndChangeSceneEnum(GameScene.CookbookFound);
                break;
            case GameScene.CookbookFound:
                FadeAndChangeSceneEnum(GameScene.Level2);
                break;

            case GameScene.Level2:
                FadeAndChangeSceneEnum(GameScene.Level3);
                break;
            case GameScene.Level3:
                FadeAndChangeSceneEnum(GameScene.Level4);
                break;
            case GameScene.Level4:
                ResetMemoryRequirement();
                FadeAndChangeSceneEnum(GameScene.Level5);
                break;
            default:
                Debug.LogWarning("No next level defined for current scene!");
                break;
        }
    }

    public Coroutine FadeIn(float duration = 1f)
    {
        if (playerHandler != null)
            playerHandler.canInteractWithStuff = false;
        return StartCoroutine(fadeOverlay.FadeIn(duration));
    }

    public Coroutine FadeOut(float duration = 1f)
    {
        if(playerHandler != null)
            playerHandler.canInteractWithStuff = true;
        return StartCoroutine(fadeOverlay.FadeOut(duration));
    }

    public void TriggerEverythingComeIn(float delay)
    {
        StartCoroutine(triggerEverything(delay));
    }

    IEnumerator triggerEverything(float delay)
    {
        yield return new WaitForSeconds(delay);

        OnSpecialEvent?.Invoke(0);
    }

    public void CompletionEvent()
    {
        OnCompletionEvent?.Invoke();
    }
}