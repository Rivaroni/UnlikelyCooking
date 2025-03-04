using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeHandler : Container
{
    [Header("Swipe Settings")]
    [SerializeField] private int requiredSwipeCount = 3;
    [SerializeField] private MotionShape[] swipeMotions;
    
    [Header("Sprites")]
    [SerializeField] private Sprite[] progressSprites;
    [SerializeField] private Sprite completedSprite;
    
    // Added missing reference
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // Added missing references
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
        Debug.Log("SwipeHandler Awake");
        // Initialize the spriteRenderer if not set in inspector
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        
        // Initialize the interactionValidator
        interactionValidator = FindObjectOfType<InteractionValidator>();
        if (interactionValidator == null)
        {
            Debug.LogWarning("InteractionValidator component not found in scene");
        }
        
        // Initialize the recipeHandler
        recipeHandler = FindObjectOfType<RecipeHandler>();
        if (recipeHandler == null)
        {
            Debug.LogWarning("RecipeHandler component not found in scene");
        }
        
        motionRecognition = FindObjectOfType<MotionRecognition>();
        if (motionRecognition == null)
        {
            Debug.LogError("MotionRecognition component not found in scene");
        }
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
            
            Debug.Log($"Next swipe motion set: {motionIndex}");
        }
    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null)
        {
            Debug.LogWarning("SpriteRenderer is missing. Cannot update visual.");
            return;
        }
        
        if (isComplete && completedSprite != null)
        {
            spriteRenderer.sprite = completedSprite;
            return;
        }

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
        
        // This is the only place we call the validator - when the folding is complete
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Fold);
        }
        
        ingredient.EnableInteractions(true);
        Debug.Log("Swipe sequence complete!");
    }

    public void StartFolding(ToolType toolType)
    {
        if (isActive || isComplete)
        {
            return;
        }
        
        // Check if current recipe step expects a Fold interaction for this object
        if (!IsFoldInteractionExpected())
        {
            Debug.Log("Fold interaction not expected in current recipe step");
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
            return false;
            
        RecipeStep currentStep = recipeHandler.GetCurrentStep();
        if (currentStep == null)
            return false;
            
        InteractiveObjectType objectType = InteractiveObjectHandler.Instance?.GetObjectType(gameObject) ?? InteractiveObjectType.None;
        if (objectType == InteractiveObjectType.None)
            return false;
            
        foreach (var interaction in currentStep.validInteractions)
        {
            if (interaction.TargetObjectType == objectType && 
                interaction.InteractionType == RecipeInteractionType.Fold &&
                !interaction.isCompleted)
            {
                Debug.Log("Fold interaction expected");
                return true;
            }
        }
        Debug.Log("Fold interaction not expected");
        return false;
    }
    // Override to handle the case when a player tries to place an ingredient on this
    public override bool AddIngredient(Ingredient ingredient)
    {
        // We don't actually add ingredients to this container
        Debug.Log("SwipeHandler: Ingredient placement attempted");
        return false; // Return false so the ingredient stays where it is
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