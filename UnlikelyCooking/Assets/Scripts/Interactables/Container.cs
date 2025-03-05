using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;

public enum CookingState
{
    Raw,
    Cooking,
    Cooked
}

[System.Serializable]
public class CookingSpriteStages
{
    public InteractiveObjectType ingredientType;
    public Sprite containerSprite;
    public bool hideIngredient = true;
}


public class Container : MonoBehaviour
{
    public CookingState cookingState;
    protected List<Ingredient> containedIngredients;
    [SerializeField] protected float temperature;
    [SerializeField] protected SpriteData sprites;

    protected SpriteRenderer spriteRenderer;

    protected InteractionValidator interactionValidator;

    protected virtual void Awake()
    {
        interactionValidator = FindObjectOfType<InteractionValidator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // we can check here if the ingredient is in the right order as the cookbook
    public virtual bool AddIngredient(Ingredient ingredient) 
    {
        if(containedIngredients == null)
        {
            containedIngredients = new List<Ingredient>();
        }
        
        if (containedIngredients.Contains(ingredient) || ingredient == null)
        {
            return false;
        }

        if (!ingredient.CanSetContainer())
        {
            return false;
        }
        
        if (interactionValidator != null)
        {
            bool isFreePlace = interactionValidator.ValidateInteraction(
                ingredient.gameObject, RecipeInteractionType.FreePlacement);
                
            if (!isFreePlace)
            {
                bool isMixingBowl = this is MixingBowl;
                
                RecipeInteractionType interactionType = isMixingBowl ? 
                    RecipeInteractionType.PlaceInBowl : 
                    RecipeInteractionType.PlaceInContainer;
                
                bool isValid = interactionValidator.ValidateInteraction(
                    ingredient.gameObject, interactionType);
                    
                if (!isValid)
                {
                    return false;
                }

                InteractiveObjectHandler objectHandler = InteractiveObjectHandler.Instance;
                if (objectHandler != null)
                {
                    InteractiveObjectType ingredientType = objectHandler.GetObjectType(ingredient.gameObject);
                    if (ingredientType != InteractiveObjectType.Meat)
                    {
                        // Not meat, so disable interactions
                        ingredient.EnableInteractions(false);
                    }
                    // If it is meat, leave interactions enabled
                }
            }
            else
            {
                ingredient.EnableInteractions(true);
            }
        }

        Vector3 worldPos = ingredient.transform.position;

        containedIngredients.Add(ingredient);
        ingredient.transform.SetParent(transform);

        var interactable = ingredient.GetComponent<InteractableHandler>();
        if (interactable != null)
        {
            interactable.OnParentChanged();
        }

        ingredient.transform.position = worldPos;
        ingredient.SetContainer(this);
        

        Debug.Log($"Successfully added {ingredient.name} to container");

        if(ingredient.name == "MeasuringCup" || ingredient.name == "ShakenFullCup" || ingredient.name == "RamenBowl" || ingredient.name == "SoySauce" || ingredient.name == "Honey")
        {
            Debug.Log("Measuring cup added to container do special logic");
            RemoveIngredient(ingredient);
            SpecialContainer container = ingredient.GetComponent<SpecialContainer>();
            if(container != null)
                container.ResetMeasuringCupFill();
            return false;
        }

        //TODO: add specifal thing if ingredient.name is measuringcup

        ChangeSprite(ingredient);

        return true;
    }


    public virtual void RemoveIngredient(Ingredient ingredient)
    {
        Debug.Log("Ingredient removed from container");
        containedIngredients.Remove(ingredient);
        ingredient.transform.SetParent(null);
        ingredient.EnableIngredientSprite();
        ingredient.SetContainer(null);

        if (containedIngredients.Count == 0 && spriteRenderer != null && sprites != null)
        {
            //spriteRenderer.sprite = sprites.defaultSprite;
        }

        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(ingredient.gameObject, RecipeInteractionType.FreePlacement);

            bool isMixingBowl = this is MixingBowl;
            
            RecipeInteractionType interactionType = isMixingBowl ? 
                RecipeInteractionType.RemoveFromBowl : 
                RecipeInteractionType.RemoveFromContainer;

            SpecialContainer container = ingredient.gameObject.GetComponent<SpecialContainer>();
            if(container != null)
            {
                container.ResetMeasuringCupFill();
                return;
            }
                
                
            interactionValidator.ValidateInteraction(ingredient.gameObject, interactionType);
        }
    }

    public virtual bool AddSpread(GameObject target)
    {
        bool isValid = false;
        
        if (interactionValidator != null)
        {
           isValid = interactionValidator.ValidateInteraction(target, RecipeInteractionType.Spread);
            
        }

        return isValid;
    }

    public virtual void SetDefaultSprite()
    {
        if (spriteRenderer != null && sprites != null)
        {
            spriteRenderer.sprite = sprites.defaultSprite;
        }
    }

    public virtual void SetTemperature(float temp) // Will make more complex
    {
        temperature = temp;
    }

    public virtual float GetTemperature()
    {
        return temperature;
    }

    protected virtual void ChangeSprite(Ingredient ingredient)
    {
        if (ingredient == null || spriteRenderer == null) return;
        
        InteractiveObjectHandler objectHandler = InteractiveObjectHandler.Instance;
        if (objectHandler == null)
        {
            return;
        }
        
        InteractiveObjectType ingredientType = objectHandler.GetObjectType(ingredient.gameObject);
        
        foreach (var mapping in sprites.stages)
        {
            if (mapping.ingredientType == ingredientType)
            {
                if (mapping.containerSprite != null)
                {
                    spriteRenderer.sprite = mapping.containerSprite;
                    //transform.DOPunchScale(Vector3.one * 0.025f, 0.3f);
                }
                
                if (mapping.hideIngredient)
                {
                    SpriteRenderer ingredientRenderer = ingredient.GetComponent<SpriteRenderer>();
                    if (ingredientRenderer != null)
                    {
                        ingredientRenderer.enabled = false;
                    }
                }
                
                return;
            }
        }
    }

    public virtual List<Ingredient> GetContainedIngredients()
    {
        return containedIngredients;
    }
}