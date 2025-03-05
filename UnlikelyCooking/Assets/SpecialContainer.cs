using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialContainer : Ingredient
{
    public SpriteRenderer fillSprite;
    public Vector2 minMaxLemon, minMaxAlcohol; //The min and max amount of alcohol needed to use for the drink, if over max maybe we restart level
    public ToolType currentlyFilledWith;
    public IngredientData lemon, alcohol;

    private float baseFillSpriteY;
    public float currentLemon, currentAlcohol;

    public Color lemonColor;
    public Color cognacColor;

 public override bool CanInteract(ToolType currentTool)
    {
        if (!IsPartOfActiveRecipe())
        {
            return false;
        }

        RecipeHandler recipeHandler = RecipeHandler.Instance;
        RecipeStep currentStep = recipeHandler.GetCurrentStep();


        bool isValidInteraction = false;
        RecipeInteractionType expectedInteractionType = RecipeInteractionType.MeasuringCupFilledLem;

        if (currentTool == ToolType.Alcohol)
        {
            expectedInteractionType = RecipeInteractionType.MeasuringCupFilledAlc;
        }
        else if (currentTool == ToolType.Lemon)
        {
            expectedInteractionType = RecipeInteractionType.MeasuringCupFilledLem;
        }

        foreach (var interaction in currentStep.validInteractions)
        {
            if (interaction.TargetObjectType == InteractiveObjectType.MeasuringCup &&
                interaction.TargetObject == gameObject &&
                interaction.InteractionType == expectedInteractionType)
            {
                isValidInteraction = true;
                break;
            }
        }

        bool canPour = currentTool == currentlyFilledWith || currentlyFilledWith == ToolType.Hand;

        if ((currentTool == ToolType.Alcohol || currentTool == ToolType.Lemon) && canPour && isValidInteraction)
        {
            return true;
        }

        if (currentTool == ToolType.Hand)
        {
            return true;
        }

        return false;
    }

    private bool IsPartOfActiveRecipe()
    {
        RecipeHandler recipeHandler = RecipeHandler.Instance;
        if (recipeHandler == null)
            return false;

        Recipe activeRecipe = recipeHandler.GetActiveRecipe();
        if (activeRecipe == null)
            return false;

        RecipeStep currentStep = recipeHandler.GetCurrentStep();
        if (currentStep == null)
            return false;


        foreach (var interaction in currentStep.validInteractions)
        {
            if (interaction.TargetObjectType == InteractiveObjectType.MeasuringCup &&
                interaction.TargetObject == gameObject)
            {
                return true;
            }
        }



        return false;
    }

   public override void OnInteract(ToolType toolUsed)
{
    if (!IsPartOfActiveRecipe())
        return;

    if (toolUsed == ToolType.Lemon)
    {
        currentlyFilledWith = ToolType.Lemon;
        currentLemon += Time.deltaTime;
        
        if (currentLemon >= minMaxLemon.x && currentLemon <= minMaxLemon.y)
        {
            if (Mathf.Approximately(currentLemon, minMaxLemon.x + Time.deltaTime))
            {
                Debug.Log("lemon reached minimum amount");
            }
        }
        else if (currentLemon > minMaxLemon.y)
        {
            Debug.Log("lemon exceeded maximum amount!");
        }
        
        fillSprite.color = lemonColor;
        fillSprite.size = fillSprite.size + Vector2.up * Time.deltaTime;
    }

    if (toolUsed == ToolType.Alcohol)
    {
        currentlyFilledWith = ToolType.Alcohol;
        currentAlcohol += Time.deltaTime;
        
        if (currentAlcohol >= minMaxAlcohol.x && currentAlcohol <= minMaxAlcohol.y)
        {
            if (Mathf.Approximately(currentAlcohol, minMaxAlcohol.x + Time.deltaTime))
            {
                Debug.Log("alcohol reached minimum amount");
            }
            
        }
        else if (currentAlcohol > minMaxAlcohol.y)
        {
            Debug.Log("alcohol exceeded maximum amount!");
        }
        
        fillSprite.color = cognacColor;
        fillSprite.size = fillSprite.size + Vector2.up * Time.deltaTime;
    }

    if (toolUsed == ToolType.Hand)
    {
        base.OnHandInteraction();
    }
}

public override bool CanSetContainer()
{
    if (!IsPartOfActiveRecipe())
        return false;
        
    if (currentlyFilledWith == ToolType.Hand)
        return false;

    if (currentlyFilledWith == ToolType.Alcohol)
    {
            //if (currentAlcohol >= minMaxAlcohol.x && currentAlcohol <= minMaxAlcohol.y)
            if (currentAlcohol >= minMaxAlcohol.x)
            {
            if (interactionValidator != null)
            {
                interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.MeasuringCupFilledAlc);
            }
            
            data = alcohol;
            currentAlcohol = 0;
            return true;
        }
        return false;
    }

    if (currentlyFilledWith == ToolType.Lemon)
    {
        //if (currentLemon >= minMaxLemon.x && currentLemon <= minMaxLemon.y)
        if (currentLemon >= minMaxLemon.x)
        {
            if (interactionValidator != null)
            {
                interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.MeasuringCupFilledLem);
            }
            
            data = lemon;
            currentLemon = 0;
            return true;
        }
        return false;
    }

    return false;
}

    public void ResetMeasuringCupFill()
    {
        fillSprite.size = new Vector2(fillSprite.size.x, baseFillSpriteY);
        currentLemon = 0f;
        currentAlcohol = 0f;
        currentlyFilledWith = ToolType.Hand;
    }

    public override void UpdateSprite(bool doHover = false)
    {
        return;
    }
}