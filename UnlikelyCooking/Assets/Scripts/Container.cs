using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Container : MonoBehaviour
{
    private List<Ingredient> containedIngrediants;
    private float temperature;

    public void AddIngrediant(Ingredient ingredient)
    {
        containedIngrediants.Add(ingredient);
    }

    public void RemoveIngrediant(Ingredient ingredient)
    {
        containedIngrediants.Remove(ingredient);
    }

    public void RecieveHeat(float heat) // Will make more complex
    {
        temperature = heat;
    }
}
