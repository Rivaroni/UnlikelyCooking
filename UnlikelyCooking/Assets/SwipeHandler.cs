using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeHandler : Container
{
    [SerializeField] private int requiredSwipeCount = 3;
    [SerializeField] private MotionShape[] swipeMotions;
    
    [SerializeField] private Sprite[] progressSprites;
    [SerializeField] private Sprite completedSprite;
    
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private InteractionValidator interactionValidator;
    private RecipeHandler recipeHandler;
    
    private int currentSwipeCount = 0;
    private bool isActive = false;
    private bool isComplete = false;
    
    private MotionRecognition motionRecognition;

    public Ingredient ingredient;

    protected override void Awake()
    {
        base.Awake();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        interactionValidator = FindObjectOfType<InteractionValidator>();
        
        recipeHandler = FindObjectOfType<RecipeHandler>();
        
        motionRecognition = FindObjectOfType<MotionRecognition>();
    }

    private void Update()
    {
        if (isActive && !isComplete)
        {
            if (motionRecognition != null && motionRecognition.IsMotionDetected())
            {
                RegisterSwipe();
            }
        }
    }

    private void RegisterSwipe()
    {
        currentSwipeCount++;
        Debug.Log($"Swipe {currentSwipeCount}/{requiredSwipeCount} registered");
        
        UpdateVisual();
        
        if (currentSwipeCount >= requiredSwipeCount)
        {
            CompleteSequence();
        }
        else
        {
            SetNextMotion();
            
            if (motionRecognition != null)
            {
                motionRecognition.EndDetection();
                motionRecognition.BeginDetection();
            }
        }
    }

    private void SetNextMotion()
    {
        if (swipeMotions != null && swipeMotions.Length > 0)
        {
            int motionIndex = currentSwipeCount % swipeMotions.Length;
            motionRecognition.motionShape = swipeMotions[motionIndex];
            
        }
    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null)
        {
            return;
        }
        
        if (isComplete && completedSprite != null)
        {
            spriteRenderer.sprite = completedSprite;
            return;
        }

        if(progressSprites == null || progressSprites.Length == 0)
            return;

        int spriteIndex = Mathf.Min(currentSwipeCount, progressSprites.Length - 1);
        
        if (progressSprites != null && progressSprites.Length > spriteIndex)
        {
            spriteRenderer.sprite = progressSprites[spriteIndex];
        }
    }

    private void CompleteSequence()
    {
        isComplete = true;
        isActive = false;
        
        if (motionRecognition != null)
        {
            motionRecognition.EndDetection();
        }
        
        UpdateVisual();
        
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Fold);
        }

        if(ingredient != null)
        {
            ingredient.EnableInteractions(true);
        }

        
        Debug.Log("Swipe sequence complete!");
    }

    public void StartFolding(ToolType toolType)
    {

        if (isActive)
        {
            return;
        }
        
        if (isComplete)
        {
            return;
        }
        
        if (!IsFoldInteractionExpected())
        {
            return;
        }
        
        isActive = true;
        
        if (motionRecognition != null && swipeMotions != null && swipeMotions.Length > 0)
        {
            motionRecognition.motionShape = swipeMotions[currentSwipeCount % swipeMotions.Length];
            motionRecognition.BeginDetection();
        }

        
        Debug.Log("Started folding detection");
    }

    public void EndFolding()
    {
        if (!isActive)
        {
            return;
        }
        
        isActive = false;
        
        if (motionRecognition != null)
        {
            motionRecognition.EndDetection();
        }
        
        Debug.Log("Stopped folding detection");
    }

    private bool IsFoldInteractionExpected()
    {
        
        if (recipeHandler == null)
        {
            return false;
        }
            
        RecipeStep currentStep = recipeHandler.GetCurrentStep();
        if (currentStep == null)
        {
            return false;
        }
        

        InteractiveObjectType objectType = InteractiveObjectHandler.Instance?.GetObjectType(gameObject) ?? InteractiveObjectType.None;
        if (objectType == InteractiveObjectType.None)
        {
            return false;
        }
            
        foreach (var interaction in currentStep.validInteractions)
        {
            
            if (interaction.TargetObjectType == objectType && 
                interaction.InteractionType == RecipeInteractionType.Fold &&
                !interaction.isCompleted)
            {
                return true;
            }
        }
        
        Debug.Log("Fold interaction not expected");
        return false;
    }

    public override bool AddIngredient(Ingredient ingredient)
    {
        return false;
    }

    public MotionShape GetCurrentMotionShape()
    {
        if (swipeMotions != null && swipeMotions.Length > 0)
        {
            return swipeMotions[currentSwipeCount % swipeMotions.Length];
        }
        return null;
    }

    public bool IsComplete()
    {
        return isComplete;
    }

    public bool IsActive()
    {
        return isActive;
    }

    public void Reset()
    {
        currentSwipeCount = 0;
        isComplete = false;
        isActive = false;
        UpdateVisual();
    }
}