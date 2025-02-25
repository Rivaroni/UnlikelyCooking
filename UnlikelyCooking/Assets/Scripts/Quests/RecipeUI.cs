using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RecipeUI : MonoBehaviour
{
    [SerializeField] private GameObject recipePanel;
    [SerializeField] private TextMeshProUGUI recipeTitleText;
    [SerializeField] private List<TextMeshProUGUI> stepTexts = new List<TextMeshProUGUI>();
    
    private RecipeHandler recipeHandler;
    
    private void Start()
    {
        recipeHandler = RecipeHandler.Instance;
        
        if (recipeHandler == null)
        {
            Debug.LogError("Recipe Handler not found!");
            return;
        }
        
        recipeHandler.OnRecipeStarted += HandleRecipeStarted;
        recipeHandler.OnStepStarted += HandleStepStarted;
        recipeHandler.OnStepCompleted += HandleStepCompleted;
        recipeHandler.OnRecipeCompleted += HandleRecipeCompleted;
        
        if (recipePanel) recipePanel.SetActive(false);
    }
    
    private void OnDestroy()
    {
        if (recipeHandler != null)
        {
            recipeHandler.OnRecipeStarted -= HandleRecipeStarted;
            recipeHandler.OnStepStarted -= HandleStepStarted;
            recipeHandler.OnStepCompleted -= HandleStepCompleted;
            recipeHandler.OnRecipeCompleted -= HandleRecipeCompleted;
        }
    }
    
    private void HandleRecipeStarted(Recipe recipe)
    {
        recipeTitleText.text = recipe.recipeTitleText;
        
        UpdateAllStepTexts(recipe);
    }
    
    private void HandleStepStarted(RecipeStep step)
    {
        UpdateAllStepTexts(recipeHandler.GetActiveRecipe());
        HighlightCurrentStep();
    }
    
    private void HandleStepCompleted(RecipeStep step)
    {
        int stepIndex = recipeHandler.GetActiveRecipe().steps.IndexOf(step);
        if (stepIndex >= 0 && stepIndex < stepTexts.Count)
        {
            stepTexts[stepIndex].color = Color.green;
        }
        
        HighlightCurrentStep();
    }
    
    private void HandleRecipeCompleted(Recipe recipe)
    {
        foreach (var text in stepTexts)
        {
            text.color = Color.green;
        }
    }
    
    private void UpdateAllStepTexts(Recipe recipe)
    {
        foreach (var text in stepTexts)
        {
            text.text = "";
            text.color = Color.white;
        }
        
        for (int i = 0; i < recipe.steps.Count && i < stepTexts.Count; i++)
        {
            RecipeStep step = recipe.steps[i];
            stepTexts[i].text = step.isHidden ? "???" : step.instruction;
            
            if (step.isCompleted)
            {
                stepTexts[i].color = Color.green;
            }
        }
        HighlightCurrentStep();
    }
    
    private void HighlightCurrentStep()
    {
        for (int i = 0; i < stepTexts.Count; i++)
        {
            RecipeStep step = null;
            
            if (recipeHandler.GetActiveRecipe() != null && 
                i < recipeHandler.GetActiveRecipe().steps.Count)
            {
                step = recipeHandler.GetActiveRecipe().steps[i];
            }
            
            if (step != null && step.isCompleted)
            {
                stepTexts[i].color = Color.green;
            }
            else
            {
                stepTexts[i].color = Color.white;
            }
        }
        
        int currentIndex = recipeHandler.GetCurrentStepIndex();
        if (currentIndex >= 0 && currentIndex < stepTexts.Count)
        {
            stepTexts[currentIndex].color = new Color(1f, 0.8f, 0.2f);
        }
    }
    
    public void ToggleRecipePanel()
    {
        if (recipePanel)
        {
            recipePanel.SetActive(!recipePanel.activeSelf);
            
            if (recipePanel.activeSelf && recipeHandler.GetActiveRecipe() != null)
            {
                UpdateAllStepTexts(recipeHandler.GetActiveRecipe());
            }
        }
    }
}