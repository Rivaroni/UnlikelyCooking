using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class RecipeHandler : MonoBehaviour
{
    public static RecipeHandler Instance { get; private set; }

    [SerializeField] private List<Recipe> availableRecipes = new List<Recipe>();
    [SerializeField] private Recipe activeRecipe;

    private int currentStepIndex = 0;

    [SerializeField] public bool requiresMemoryBeforeStart = false;
    
    private bool memoryWatched = false;
    public bool MemoryWatched 
    { 
        get { return memoryWatched; } 
        set { memoryWatched = value; }
    }
    
    private string firstSceneName;
    [SerializeField] private HashSet<string> visitedScenes = new HashSet<string>();

    public event Action<Recipe> OnRecipeStarted;
    public event Action<RecipeStep> OnStepStarted;
    public event Action<RecipeStep, StepInteraction> OnInteractionCompleted;
    public event Action<RecipeStep> OnStepCompleted;
    public event Action<Recipe> OnRecipeCompleted;

    public event Action<string> OnWaitMessageDisplay;

    private WaitInteractionHandler waitHandler;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            firstSceneName = SceneManager.GetActiveScene().name;
            visitedScenes.Add(firstSceneName);
            
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    string currentSceneName = scene.name;
    
    // Check if this is the current "first" scene of the game session
    // This allows the first scene to update when starting at different points in the game
    if (string.IsNullOrEmpty(firstSceneName))
    {
        firstSceneName = currentSceneName;
        visitedScenes.Add(currentSceneName);
        requiresMemoryBeforeStart = false;
        memoryWatched = true;
        Debug.Log($"First scene set to: {firstSceneName}");
    }
    else
    {
        bool isFirstTimeInThisScene = !visitedScenes.Contains(currentSceneName);
        
        if (isFirstTimeInThisScene)
        {
            requiresMemoryBeforeStart = true;
            memoryWatched = false;
        }
        else
        {
            requiresMemoryBeforeStart = false;
            memoryWatched = true;
        }
        
        visitedScenes.Add(currentSceneName);
    }
    
    Debug.Log($"Scene loaded: {currentSceneName}, First scene: {firstSceneName}, requiresMemoryBeforeStart: {requiresMemoryBeforeStart}");
    StartRecipe(currentSceneName);
}
    
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        waitHandler = WaitInteractionHandler.Instance;
    }

    public void StartRecipe(string recipeID)
    {
        Recipe recipe = availableRecipes.Find(r => r.recipeID == recipeID);
        if (recipe == null)
        {
            return;
        }

        recipe.Reset();
        InitializeRecipe(recipe);

        activeRecipe = recipe;
        currentStepIndex = 0;

        OnRecipeStarted?.Invoke(activeRecipe);

        if (activeRecipe.steps.Count > 0)
        {
            OnStepStarted?.Invoke(activeRecipe.steps[0]);
            LogValidInteractions(activeRecipe.steps[0]);
            CheckAndInitiateWaitingStep(activeRecipe.steps[0]);
        }
    }

    private void LogValidInteractions(RecipeStep step)
    {
        Debug.Log($"Valid interactions for step '{step.instruction}':");
        foreach (var interaction in step.validInteractions)
        {
            Debug.Log($"Target Type: '{interaction.TargetObjectType}', Interaction Type: '{interaction.InteractionType}'");

            if(interaction.InteractionType == RecipeInteractionType.EnableCollider){
                TryCompleteInteraction(interaction.TargetObject, interaction.InteractionType);
            }

            if(interaction.InteractionType == RecipeInteractionType.DisableCollider){
                TryCompleteInteraction(interaction.TargetObject, interaction.InteractionType);
            }

            if(interaction.TargetObjectType == InteractiveObjectType.StoveKnob)
            {
                HeatHandler heat = FindObjectOfType<HeatHandler>();
                if(heat != null)
                {
                    float temp = heat.container.GetTemperature();
                    if(temp > 0)
                    {
                        CompleteCurrentStep();
                    }

                    if(interaction.InteractionType == RecipeInteractionType.TurnOffHeat)
                    {
                        heat.ResetHeat();
                        CompleteCurrentStep();
                    }
                }

            }
        }
    }

    public bool TryCompleteInteraction(GameObject targetObject, RecipeInteractionType interactionType)
    {
        if (activeRecipe == null || currentStepIndex >= activeRecipe.steps.Count)
        {
            return false;
        }

        RecipeStep currentStep = activeRecipe.steps[currentStepIndex];
        Debug.Log($"Current step: {currentStep.instruction}");
        InteractiveObjectType targetType = GetObjectType(targetObject);

        if (targetType == InteractiveObjectType.None)
        {
            return false;
        }

        if (interactionType == RecipeInteractionType.Wait && currentStep.isWaitingStep)
        {
            CompleteCurrentStep();
            return true;
        }

        if (interactionType == RecipeInteractionType.FreePlacement)
        {
            return true;
        }

        StepInteraction matchingInteraction = currentStep.validInteractions.Find(i =>
            i.TargetObjectType == targetType &&
            i.InteractionType == interactionType &&
            !i.isCompleted);

        if (matchingInteraction != null)
        {
            if (currentStep.enforceOrder)
            {
                int interactionIndex = currentStep.validInteractions.IndexOf(matchingInteraction);

                if (interactionIndex > 0)
                {
                    for (int i = 0; i < interactionIndex; i++)
                    {
                        if (currentStep.validInteractions[i].InteractionType == RecipeInteractionType.FreePlacement)
                        {
                            continue;
                        }

                        if(currentStep.validInteractions[i].InteractionType == RecipeInteractionType.EnableCollider)
                        {
                            targetObject.GetComponent<Collider2D>().enabled = true;
                            continue;
                        }

                        if(currentStep.validInteractions[i].InteractionType == RecipeInteractionType.DisableCollider)
                        {
                            targetObject.GetComponent<Collider2D>().enabled = false;
                            continue;
                        }


                        if (!currentStep.validInteractions[i].isCompleted)
                        {
                            Debug.Log($"Interaction order enforced! Need to complete previous interactions first.");
                            return false;
                        }
                    }
                }
            }

            matchingInteraction.isCompleted = true;
            OnInteractionCompleted?.Invoke(currentStep, matchingInteraction);

            bool allInteractionsCompleted = true;
            foreach (var interaction in currentStep.validInteractions)
            {
                if (interaction.InteractionType == RecipeInteractionType.FreePlacement)
                {
                    continue;
                }

                if(interaction.InteractionType == RecipeInteractionType.EnableCollider)
                {
                    targetObject.GetComponent<Collider2D>().enabled = true;
                    continue;
                }

                if(interaction.InteractionType == RecipeInteractionType.DisableCollider)
                {
                    targetObject.GetComponent<Collider2D>().enabled = false;
                    continue;
                }

                if (!interaction.isCompleted)
                {
                    allInteractionsCompleted = false;
                    break;
                }
            }

            if (allInteractionsCompleted)
            {
                CompleteCurrentStep();
            }
            else
            {
                Debug.Log("Not yet complete. Some interactions still pending.");
            }

            return true;
        }
        else
        {
            return false;
        }
    }

    private void CompleteCurrentStep()
    {
        if (activeRecipe == null || currentStepIndex >= activeRecipe.steps.Count)
            return;

        RecipeStep currentStep = activeRecipe.steps[currentStepIndex];
        Debug.Log($"All interactions for step '{currentStep.instruction}' completed!");

        currentStep.isCompleted = true;
        OnStepCompleted?.Invoke(currentStep);

        currentStepIndex++;

        if (currentStepIndex < activeRecipe.steps.Count)
        {
            RevealCurrentStep();

            RecipeStep nextStep = activeRecipe.steps[currentStepIndex];
            OnStepStarted?.Invoke(nextStep);

            LogValidInteractions(nextStep);

            CheckAndInitiateWaitingStep(nextStep);
        }
        else
        {
            OnRecipeCompleted?.Invoke(activeRecipe);

            if (!string.IsNullOrEmpty(activeRecipe.completionEventID))
            {
                Debug.Log("Quest Completed");
                //GameHandler.Instance.GoToNextLevel();
                GameHandler.Instance.CompletionEvent();
            }
        }
    }

    private void CheckAndInitiateWaitingStep(RecipeStep step)
    {
        if (step.isWaitingStep && waitHandler != null && step.waitStepData != null)
        {
            GameObject targetObject = null;

            if (step.validInteractions.Count > 0)
            {
                targetObject = step.validInteractions[0].TargetObject;
            }

            if (targetObject == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(step.waitStepData.waitingMessage))
            {
                OnWaitMessageDisplay?.Invoke(step.waitStepData.waitingMessage);
            }

            if (step.waitStepData.waitingSound != null)
            {
                AudioSource.PlayClipAtPoint(step.waitStepData.waitingSound, targetObject.transform.position);
            }

            waitHandler.StartWaiting(
                targetObject,
                step.waitStepData.waitTime,
                step.waitStepData.stateChangesOnComplete
            );

            Debug.Log($"Started waiting step '{step.instruction}' for {step.waitStepData.waitTime} seconds");
        }
    }

    public RecipeStep GetCurrentStep()
    {
        if (activeRecipe != null && currentStepIndex < activeRecipe.steps.Count)
        {
            return activeRecipe.steps[currentStepIndex];
        }
        return null;
    }

    public bool CheckCurrentStep(GameObject targetObject, RecipeInteractionType interactionType)
    {
        if (activeRecipe == null || currentStepIndex >= activeRecipe.steps.Count)
        {
            return false;
        }

        RecipeStep currentStep = activeRecipe.steps[currentStepIndex];

        InteractiveObjectType targetType = GetObjectType(targetObject);

        if (targetType == InteractiveObjectType.None)
            return false;

        StepInteraction matchingInteraction = currentStep.validInteractions.Find(i =>
            i.TargetObjectType == targetType &&
            i.InteractionType == interactionType);

        return matchingInteraction != null;
    }

    public Recipe GetActiveRecipe()
    {
        return activeRecipe;
    }

    public int GetCurrentStepIndex()
    {
        return currentStepIndex;
    }

    private void RevealCurrentStep()
    {
        if (activeRecipe != null && currentStepIndex < activeRecipe.steps.Count)
        {
            RecipeStep currentStep = activeRecipe.steps[currentStepIndex];
            if (currentStep.isHidden)
            {
                currentStep.isHidden = false;
            }
        }
    }

    private InteractiveObjectType GetObjectType(GameObject obj)
    {
        return InteractiveObjectHandler.Instance?.GetObjectType(obj) ?? InteractiveObjectType.None;
    }

    public void InitializeRecipe(Recipe recipe)
    {
        for (int i = 0; i < recipe.steps.Count; i++)
        {
            recipe.steps[i].isHidden = (i > 0);
        }
    }
    
    public void ResetMemoryRequirement()
    {
        requiresMemoryBeforeStart = false;
        memoryWatched = true;
    }
}