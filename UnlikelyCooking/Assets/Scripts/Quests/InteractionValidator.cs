using UnityEngine;

public class InteractionValidator : MonoBehaviour
{
    public bool testingModeKeepFalse = false;

    private RecipeHandler recipeHandler;
    private WaitInteractionHandler waitHandler;

    private bool butterSpreadCompleted = false;
    private bool garlicSpreadCompleted = false;

    private void Start()
    {
        recipeHandler = RecipeHandler.Instance;
        waitHandler = WaitInteractionHandler.Instance;
    }

    public bool ValidateInteraction(GameObject targetObject, RecipeInteractionType interactionType)
    {
        if (testingModeKeepFalse) return true;

        if (recipeHandler == null) return true;

        if (recipeHandler.GetActiveRecipe() != null && 
        recipeHandler.requiresMemoryBeforeStart && 
        !recipeHandler.MemoryWatched)
        {
            DialogueManager.Instance?.PlayErrorDialogue(RecipeInteractionType.WatchMemory, InteractiveObjectType.None);
            return false;
        }

        if(interactionType == RecipeInteractionType.Burned)
        {
            GameHandler.Instance.RestartCurrentLevel();
        }

        if (interactionType == RecipeInteractionType.FreePlacement)
        {
            return CheckIfFreelyPlaceable(targetObject);
        }

        if (interactionType == RecipeInteractionType.Wait || 
            interactionType == RecipeInteractionType.DoneMixing)
        {
            return recipeHandler.TryCompleteInteraction(targetObject, interactionType);
        }
        
        if (interactionType == RecipeInteractionType.Spread)
        {
            InteractiveObjectType objectType = InteractiveObjectHandler.Instance?.GetObjectType(targetObject) ?? InteractiveObjectType.None;
            
            if ((objectType == InteractiveObjectType.Butter && butterSpreadCompleted) ||
                (objectType == InteractiveObjectType.Garlic && garlicSpreadCompleted))
            {
                Debug.Log($"Already spread {objectType} - no need to do it again");
                DialogueManager.Instance?.PlayErrorDialogue(RecipeInteractionType.DoneSpreading, objectType);
                return true;
            }
            
            bool isValid1 = recipeHandler.TryCompleteInteraction(targetObject, interactionType);
            
            if (isValid1)
            {
                if (objectType == InteractiveObjectType.Butter)
                    butterSpreadCompleted = true;
                else if (objectType == InteractiveObjectType.Garlic)
                    garlicSpreadCompleted = true;
                
                return true;
            }
            else
            {
                InteractiveObjectType target = InteractiveObjectHandler.Instance?.GetObjectType(targetObject) ?? InteractiveObjectType.None;
                DialogueManager.Instance?.PlayErrorDialogue(interactionType, target);
                return false;
            }
        }
        

        if (interactionType == RecipeInteractionType.PlaceInBowl)
        {
            InteractiveObjectType targetType = InteractiveObjectHandler.Instance?.GetObjectType(targetObject) ?? InteractiveObjectType.None;
            
            Transform parentTransform = targetObject.transform.parent;
            if (parentTransform != null)
            {
                MixingBowl mixingBowl = parentTransform.GetComponent<MixingBowl>();
                if (mixingBowl != null && mixingBowl.IsValidIngredient(targetType))
                {
                    recipeHandler.TryCompleteInteraction(targetObject, interactionType);
                    
                    return true;
                }
            }
        }
        
        bool isValid = recipeHandler.TryCompleteInteraction(targetObject, interactionType);

        if (!isValid)
        {
            bool skipErrorDialog = false;
            
            if (interactionType == RecipeInteractionType.PlaceInBowl || interactionType == RecipeInteractionType.MeasuringCupFilledAlc || interactionType == RecipeInteractionType.MeasuringCupFilledLem)
            {
                skipErrorDialog = true;
            }
            
            if (!skipErrorDialog)
            {
                InteractiveObjectType target = InteractiveObjectHandler.Instance?.GetObjectType(targetObject) ?? InteractiveObjectType.None;
                DialogueManager.Instance?.PlayErrorDialogue(interactionType, target);
            }

            RecipeStep currentStep = recipeHandler.GetCurrentStep();
            if (currentStep != null && currentStep.enforceOrder)
            {
                InteractiveObjectType targetType = InteractiveObjectHandler.Instance?.GetObjectType(targetObject) ?? InteractiveObjectType.None;

                StepInteraction matchingInteraction = currentStep.validInteractions.Find(i =>
                    i.TargetObjectType == targetType &&
                    i.InteractionType == interactionType &&
                    !i.isCompleted);

                if (matchingInteraction != null)
                {
                    int index = currentStep.validInteractions.IndexOf(matchingInteraction);
                    if (index > 0)
                    {
                        StepInteraction previousInteraction = currentStep.validInteractions[index - 1];
                        if (!previousInteraction.isCompleted)
                        {
                            if (interactionType != RecipeInteractionType.PlaceInBowl &&
                                (interactionType == RecipeInteractionType.PlaceInContainer))
                            {
                                ReturnObjectToPlace(targetObject);
                            }

                            return interactionType == RecipeInteractionType.PlaceInBowl;
                        }
                    }
                }
            }

            if (interactionType == RecipeInteractionType.PlaceInBowl)
            {
                InteractiveObjectType targetType = InteractiveObjectHandler.Instance?.GetObjectType(targetObject) ?? InteractiveObjectType.None;
                Transform parentTransform = targetObject.transform.parent;
                
                if (parentTransform != null)
                {
                    MixingBowl mixingBowl = parentTransform.GetComponent<MixingBowl>();
                    if (mixingBowl != null && mixingBowl.IsValidIngredient(targetType))
                    {
                        return true;
                    }
                }
            
                ReturnObjectToPlace(targetObject);
                return false;
            }
            else if (interactionType == RecipeInteractionType.PlaceInContainer)
            {
                ReturnObjectToPlace(targetObject);
            }

            if (interactionType == RecipeInteractionType.Scissors ||
                interactionType == RecipeInteractionType.Knife ||
                interactionType == RecipeInteractionType.Tongs)
            {
                if (recipeHandler.CheckCurrentStep(targetObject, interactionType))
                {
                    recipeHandler.TryCompleteInteraction(targetObject, interactionType);
                }

                return true;
            }
        }

        if (isValid && ShouldTriggerWaitStep(targetObject, interactionType))
        {
            TriggerWaitStep(targetObject);
        }

        return isValid;
    }

    private bool CheckIfFreelyPlaceable(GameObject targetObject)
    {
        if (recipeHandler == null) return false;
        
        RecipeStep currentStep = recipeHandler.GetCurrentStep();
        if (currentStep == null || currentStep.isCompleted) return false;
        
        InteractiveObjectType targetType = (InteractiveObjectType)(InteractiveObjectHandler.Instance?.GetObjectType(targetObject));
        if (targetType == InteractiveObjectType.None) return false;
        
        foreach (var interaction in currentStep.validInteractions)
        {
            if (interaction.TargetObjectType == targetType && 
                interaction.InteractionType == RecipeInteractionType.FreePlacement)
            {
                Ingredient ingredient = targetObject.GetComponent<Ingredient>();
                if(ingredient != null)
                {
                    ingredient.EnableInteractions(true);
                }
                return true;
            }
        }
        
        return false;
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
    
    public void ResetSpreadStates()
    {
        butterSpreadCompleted = false;
        garlicSpreadCompleted = false;
    }
}