using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Cooking/Recipe")]
public class Recipe : ScriptableObject
{
    public string recipeID;
    public string recipeTitleText;
    [TextArea(3, 10)]
    public string description;
    
    public List<RecipeStep> steps = new List<RecipeStep>();
    
    public string completionEventID;
    
    public void Reset()
    {
        foreach (var step in steps)
        {
            step.isCompleted = false;
            foreach (var interaction in step.validInteractions)
            {
                interaction.isCompleted = false;
            }
        }
    }
}