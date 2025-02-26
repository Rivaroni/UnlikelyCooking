using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CookingState
{
    Raw,
    Cooking,
    Cooked
}

public class Container : MonoBehaviour
{
    public CookingState cookingState;
    private List<Ingredient> containedIngredients;
    [SerializeField] private float temperature;
    [SerializeField] private SpriteData sprites;

    private InteractionValidator interactionValidator;

    private void Awake()
    {
        interactionValidator = FindObjectOfType<InteractionValidator>();
    }

    // we can check here if the ingredient is in the right order as the cookbook
     public bool AddIngredient(Ingredient ingredient) 
    { 
        if(containedIngredients == null)
        {
            containedIngredients = new List<Ingredient>();
        }
        
        if (containedIngredients.Contains(ingredient) || ingredient == null)
        {
            return false;
        }
        
        if (interactionValidator != null)
        {
            bool isValid = interactionValidator.ValidateInteraction(
                ingredient.gameObject, RecipeInteractionType.PlaceInContainer);
            
            if (!isValid)
            {
                return false;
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

        Debug.Log($"[Container] Successfully added {ingredient.name} to container");
        return true;
    }


    public void RemoveIngredient(Ingredient ingredient)
    {
        Debug.Log("Ingredient removed from container");
        containedIngredients.Remove(ingredient);
        ingredient.transform.SetParent(null);
        ingredient.SetContainer(null);
    }

    public void SetTemperature(float temp) // Will make more complex
    {
        temperature = temp;
    }

    public float GetTemperature()
    {
        return temperature;
    }
}
