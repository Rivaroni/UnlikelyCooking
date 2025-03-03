using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialContainer : Ingredient
{
    public SpriteRenderer fillSprite;
    public Vector2 minMaxLemon, minMaxAlchohol; //The min and max amount of alcohol needed to use for the drink, if over max maybe we restart level
    public ToolType currentlyFilledWith;
    public IngredientData lemon, alcohol;

    private float baseFillSpriteY;
    public float currentLemon, currentAlcohol;

    public override bool CanInteract(ToolType currentTool)
    {
        bool canPour = currentTool == currentlyFilledWith || currentlyFilledWith == ToolType.Hand;

        if(currentTool == ToolType.Alcohol && canPour)
        {
            return true;
        }

        if(currentTool == ToolType.Lemon && canPour)
        {
            return true;
        }

        if(currentTool == ToolType.Hand)
        {
            return true;
        }

        return false;
    }

    public override void OnInteract(ToolType toolUsed)
    {
        if (toolUsed == ToolType.Lemon)
        {
            currentlyFilledWith = ToolType.Lemon;
            currentLemon += Time.deltaTime;
            if(currentLemon > minMaxLemon.x)
            {
                if (interactionValidator != null)
                {
                    interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.MeasuringCupFilledLem);
                }
                Debug.Log("lemon filled measuring cup to min");
            }
            fillSprite.color = Color.yellow;
            fillSprite.size = fillSprite.size + Vector2.up * Time.deltaTime;
        }

        if (toolUsed == ToolType.Alcohol)
        {
            currentlyFilledWith = ToolType.Alcohol;
            currentLemon += Time.deltaTime;
            if(currentLemon > minMaxLemon.x)
            {
                if (interactionValidator != null)
                {
                    interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.MeasuringCupFilledAlc);
                }
                Debug.Log("alc filled measuring cup to min");
            }
            fillSprite.color = Color.red;
            fillSprite.size = fillSprite.size + Vector2.up * Time.deltaTime;
        }

        if (toolUsed == ToolType.Hand)
        {
            base.OnHandInteraction();
        }
    }

    public void ResetMeasuringCupFill()
    {
        fillSprite.size = new Vector2(fillSprite.size.x, baseFillSpriteY);
        currentLemon = 0f;
        currentlyFilledWith = ToolType.Hand;
    }

    public override bool CanSetContainer()
    {
        // Should return container empty but have added ingrediant to container

        if (currentlyFilledWith == ToolType.Hand)
            return false;

        if(currentlyFilledWith == ToolType.Alcohol)
        {
            if(currentAlcohol > minMaxAlchohol.x && currentAlcohol < minMaxAlchohol.y)
            {
                // I don't know what you do here tbh
                Debug.Log("s");
                data = alcohol;
                currentAlcohol = 0;
                return true;
            }
        }

        if (currentlyFilledWith == ToolType.Lemon)
        {
            if (currentLemon > minMaxLemon.x && currentLemon < minMaxLemon.y)
            {
                // I don't know what you do here tbh

                data = lemon;
                currentLemon = 0;
                return true;
            }
        }

        return false;
    }

    public override void UpdateSprite(bool doHover = false)
    {
        return;
    }
}
