using UnityEngine;

public class InteractionValidator : MonoBehaviour
{
    private RecipeHandler recipeHandler;
    private WaitInteractionHandler waitHandler;
    
    private void Start()
    {
        recipeHandler = RecipeHandler.Instance;
        waitHandler = WaitInteractionHandler.Instance;
    }
    
   public bool ValidateInteraction(GameObject targetObject, RecipeInteractionType interactionType)
    {
        if (recipeHandler == null) return true;
        
        if (interactionType == RecipeInteractionType.Wait)
        {
            return recipeHandler.TryCompleteInteraction(targetObject, interactionType);
        }
        
        bool isValid = recipeHandler.TryCompleteInteraction(targetObject, interactionType);
        
        if (!isValid && interactionType == RecipeInteractionType.PlaceInContainer)
        {
            ReturnObjectToPlace(targetObject);
        }
        
        if (!isValid && (interactionType == RecipeInteractionType.Scissors || 
                        interactionType == RecipeInteractionType.Knife ||
                        interactionType == RecipeInteractionType.Tongs))
        {
            if (recipeHandler.CheckCurrentStep(targetObject, interactionType))
            {
                recipeHandler.TryCompleteInteraction(targetObject, interactionType);
            }
            
            return true;
        }
        
        if (isValid && ShouldTriggerWaitStep(targetObject, interactionType))
        {
            TriggerWaitStep(targetObject);
        }
        
        return isValid;
    }
    
    private bool ShouldTriggerWaitStep(GameObject targetObject, RecipeInteractionType interactionType)
    {
        if (recipeHandler == null || waitHandler == null) return false;
        
        RecipeStep currentStep = recipeHandler.GetCurrentStep();
        if (currentStep == null) return false;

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
            int nextStepIndex = recipeHandler.GetCurrentStepIndex() + 1;
            Recipe activeRecipe = recipeHandler.GetActiveRecipe();
            
            if (activeRecipe != null && nextStepIndex < activeRecipe.steps.Count)
            {
                RecipeStep nextStep = activeRecipe.steps[nextStepIndex];
                return nextStep.isWaitingStep;
            }
        }
        
        return false;
    }
    
    private void TriggerWaitStep(GameObject targetObject)
    {
        Debug.Log("Next step is a waiting step. It will be triggered automatically by WaitInteractionHandler.");
    }
    
    private void ReturnObjectToPlace(GameObject targetObject)
    {
        Debug.LogWarning($"[InteractionValidator] Interaction INVALID for current recipe step returning back to place");
        
        InteractableHandler handler = targetObject.GetComponent<InteractableHandler>();
        if (handler != null)
        {
            handler.PlayReturnAnimation();
        }
    }
}