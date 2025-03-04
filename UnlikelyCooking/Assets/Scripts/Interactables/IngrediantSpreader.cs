using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngrediantSpreader : Ingredient
{
    public IngredientData butterData;
    public IngredientData garlicData;
    public Container cookingContainer;

    private bool buttered = false;
    private bool garliced = false;

    private float butterTimer = 3;
    private float garlicTimer = 3;

    public override bool CanInteract(ToolType currentTool)
    {
        if (!canInteract)
        {
            //Debug.Log("Current ingrediant not currently interactable");
            return false;
        }

        switch (currentTool)
        {
            case ToolType.Garlic:
                if (garliced)
                    return false;
                break;
            case ToolType.Butter:
                if (buttered)
                    return false;
                break;
            default:
                return false;
        }

        //        Debug.Log("Current tool: " + currentTool + " - can interact: " + data.validTools.Contains(currentTool));
        return true;
    }

    public override void OnInteract(ToolType toolUsed)
    {
        // Debug.Log(data.ingredientName + " interacted with by " + toolUsed);
        switch (toolUsed) // Could switch to a dictionary with function values if this gets unreadable
        {
            case ToolType.Garlic:
                OnGarlicInteraction();
                break;
            case ToolType.Butter:
                OnButterInteraction();
                break;
        }
    }

    private void OnGarlicInteraction()
    {
        garlicTimer -= Time.deltaTime;
        Debug.Log("Garlic interaction");
        if(garlicTimer < 0)
        {
            InteractionValidator validator = FindObjectOfType<InteractionValidator>();
            if (validator != null)
            {
                validator.ValidateInteraction(gameObject, RecipeInteractionType.Spread);
                Debug.Log("Trying to validate interaction with quest");
            }
            garliced = true;
            SpreadedIngredient spreadedIngredient = GetComponent<SpreadedIngredient>();
            if (spreadedIngredient != null)
            {
                spreadedIngredient.OnInteractionEnd(ToolType.Garlic);
            }
        }
    }

    private void OnButterInteraction()
    {
        butterTimer -= Time.deltaTime;
        if (butterTimer < 0)
        {
            InteractionValidator validator = FindObjectOfType<InteractionValidator>();
            if (validator != null)
            {
                validator.ValidateInteraction(gameObject, RecipeInteractionType.Spread);
            }
            buttered = true;
        }
    }

    public override void UpdateSprite(bool doHover = false)
    {

    }

    public bool ReceiveSpread(SpreadedIngredient spreadTool)
    {
        ToolType spreadType = spreadTool.GetToolType();
        
        InteractionValidator validator = FindObjectOfType<InteractionValidator>();
        if (validator != null)
        {
            bool isValid = validator.ValidateInteraction(gameObject, RecipeInteractionType.Spread);
            if (isValid)
            {
                if (spreadType == ToolType.Butter)
                {
                    buttered = true;
                    return true;
                }
                else if (spreadType == ToolType.Garlic)
                {
                    garliced = true;
                    return true;
                }
                else if (spreadType == ToolType.MasaDough)
                {
                    Debug.Log("Masa dough spread onto cornhusk!");
                    return true;
                }
            }
        }
        
        return false;
    }
}
