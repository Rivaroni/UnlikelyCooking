using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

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
    [SerializeField] private float temperature;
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
                bool isValid = interactionValidator.ValidateInteraction(
                    ingredient.gameObject, RecipeInteractionType.PlaceInContainer);
                    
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

        ChangeSprite(ingredient);

        return true;
    }


    public void RemoveIngredient(Ingredient ingredient)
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

            interactionValidator.ValidateInteraction(ingredient.gameObject, RecipeInteractionType.RemoveFromContainer);
        }
    }

    public bool AddSpread(GameObject target)
    {
        bool isValid = false;
        
        if (interactionValidator != null)
        {
           isValid = interactionValidator.ValidateInteraction(target, RecipeInteractionType.Spread);
            
        }

        return isValid;
    }

    public void SetDefaultSprite()
    {
        if (spriteRenderer != null && sprites != null)
        {
            spriteRenderer.sprite = sprites.defaultSprite;
        }
    }

    public void SetTemperature(float temp) // Will make more complex
    {
        temperature = temp;
    }

    public float GetTemperature()
    {
        return temperature;
    }

     private void ChangeSprite(Ingredient ingredient)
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
}
