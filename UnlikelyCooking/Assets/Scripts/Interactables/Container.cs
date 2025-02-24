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

    // we can check here if the ingredient is in the right order as the cookbook
    public void AddIngredient(Ingredient ingredient) 
    {
        if(containedIngredients == null)
        {
            containedIngredients = new List<Ingredient>();
        }
        if (containedIngredients.Contains(ingredient) || ingredient == null)
        {
            Debug.Log("Invalid Ingredient");
            return;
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

        Debug.Log("Ingredient added to container");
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
