using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

public class RecipeHandler : MonoBehaviour
{
    public static RecipeHandler Instance { get; private set; }
    
    [SerializeField] private List<Recipe> availableRecipes = new List<Recipe>();
    [SerializeField] private Recipe activeRecipe;
    
    private int currentStepIndex = 0;

    [SerializeField] private string questID;
    
    public event Action<Recipe> OnRecipeStarted;
    public event Action<RecipeStep> OnStepStarted;
    public event Action<RecipeStep, StepInteraction> OnInteractionCompleted;
    public event Action<RecipeStep> OnStepCompleted;
    public event Action<Recipe> OnRecipeCompleted;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartRecipe(questID); // TODO: have the gamemanager call this with the quest ID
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
        }
    }
    
    private void LogValidInteractions(RecipeStep step)
    {
        Debug.Log($"Valid interactions for step '{step.instruction}':");
        foreach (var interaction in step.validInteractions)
        {
            Debug.Log($"Target Type: '{interaction.TargetObjectType}', Interaction Type: '{interaction.InteractionType}'");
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
        
        StepInteraction matchingInteraction = currentStep.validInteractions.Find(i => 
            i.TargetObjectType == targetType && 
            i.InteractionType == interactionType && 
            !i.isCompleted);
        
        if (matchingInteraction != null)
        {    
            matchingInteraction.isCompleted = true;
            OnInteractionCompleted?.Invoke(currentStep, matchingInteraction);
            
            bool allInteractionsCompleted = true;
            foreach (var interaction in currentStep.validInteractions)
            {
                if (!interaction.isCompleted)
                {
                    allInteractionsCompleted = false;
                    break;
                }
            }
            
            if (allInteractionsCompleted)
            {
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
                }
                else
                {
                    OnRecipeCompleted?.Invoke(activeRecipe);
                    
                    if (!string.IsNullOrEmpty(activeRecipe.completionEventID))
                    {
                        // we would call like a cutscene or something here depending on the event ID
                        Debug.Log("Quest Completed");

                        // Code below reenables ithe main ingredient if we want to take it out of the pot but we can just have scene end when cooking steps are completed
                        /*InteractiveObjectType mainIngredient = InteractiveObjectHandler.Instance.GetObjectByName(activeRecipe.completionEventID);
                        InteractiveObjectHandler.Instance.SetObjectToEnableInteraction(mainIngredient, true);*/
                    }
                }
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
}