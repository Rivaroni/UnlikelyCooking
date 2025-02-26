using UnityEngine;

public class InteractionValidator : MonoBehaviour
{
    private RecipeHandler recipeHandler;
    
    private void Start()
    {
        recipeHandler = RecipeHandler.Instance;
    }
    
   public bool ValidateInteraction(GameObject targetObject, RecipeInteractionType interactionType)
    {
        if (recipeHandler == null) return true;
        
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
        
        return isValid;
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