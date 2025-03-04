using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MixingBowl : Container
{
    [SerializeField] private List<InteractiveObjectType> requiredIngredients = new List<InteractiveObjectType>();
    [SerializeField] private InteractiveObjectType resultIngredientType;
    [SerializeField] private MotionShape mixingMotion;
    [SerializeField] private float mixingDuration = 3f;

    private List<InteractiveObjectType> currentIngredients = new List<InteractiveObjectType>();
    private bool canMix = false;
    private bool isMixing = false;
    private bool mixingComplete = false;
    private float currentMixingTime = 0f;

    private MotionRecognition motionRecognition;
    public Sprite mixedSprite;
    public GameObject mixedSpriteObject;
    public SpriteRenderer tempSpriteObject;

    public Sprite emptyBowl;

    protected override void Awake()
    {
        base.Awake();
        motionRecognition = FindObjectOfType<MotionRecognition>();
        if (motionRecognition == null)
        {
            Debug.LogError("MotionRecognition component not found in scene");
        }
        mixedSpriteObject.SetActive(false);
    }

    private void Update()
    {
        if (isMixing && !mixingComplete)
        {
            if (motionRecognition != null && motionRecognition.IsMotionDetected())
            {
                currentMixingTime += Time.deltaTime;
                
                if (currentMixingTime >= mixingDuration)
                {
                    CompleteMixing();
                }
            }
        }
    }

    public override bool AddIngredient(Ingredient ingredient)
    {
        if (mixingComplete)
        {
            Debug.Log("Mixing is already complete, can't add more ingredients");
            return false;
        }

        bool added = base.AddIngredient(ingredient);
        
        if (added)
        {
            InteractiveObjectType ingredientType = InteractiveObjectHandler.Instance.GetObjectType(ingredient.gameObject);
            
            if (!currentIngredients.Contains(ingredientType))
            {
                currentIngredients.Add(ingredientType);
                Debug.Log($"Added {ingredientType} to mixing bowl");
            }
            
            CheckIngredientsComplete();
            
            if (interactionValidator != null)
            {
                interactionValidator.ValidateInteraction(ingredient.gameObject, RecipeInteractionType.PlaceInBowl);
            }
            ingredient.ignoreHover = true;
            ingredient.spriteRenderers.sprite = emptyBowl;
            ingredient.PlayReturnAnimation();

        }
        
        return added;
    }

    private void CheckIngredientsComplete()
    {
        bool allIngredientsPresent = true;
        
        foreach (InteractiveObjectType requiredType in requiredIngredients)
        {
            if (!currentIngredients.Contains(requiredType))
            {
                allIngredientsPresent = false;
                break;
            }
        }
        
        if (allIngredientsPresent && !canMix)
        {
            canMix = true;
            Debug.Log("All required ingredients added, bowl ready for mixing");
            
            // Update the bowl's sprite to show it's ready for mixing
        }
    }

    public void StartMixing()
    {
        if (!canMix || isMixing || mixingComplete)
        {
            return;
        }
        
        isMixing = true;
        currentMixingTime = 0f;
        
        if (motionRecognition != null)
        {
            motionRecognition.motionShape = mixingMotion;
            motionRecognition.BeginDetection();
        }
        
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Stir);
        }
        
        Debug.Log("Started mixing ingredients");
    }

    public void EndMixing()
    {
        if (!isMixing)
        {
            return;
        }
        
        isMixing = false;
        
        if (motionRecognition != null)
        {
            motionRecognition.EndDetection();
        }
        
        Debug.Log("Stopped mixing ingredients");
    }

    private void CompleteMixing()
    {
        mixingComplete = true;
        isMixing = false;

        if (motionRecognition != null)
        {
            motionRecognition.EndDetection();
        }
        
        // Update bowl sprite to show mixed contents
        // Specific sprite change logic
        spriteRenderer.sprite = mixedSprite;

        // if (containedIngredients != null)
        // {
        //     foreach (Ingredient ingredient in containedIngredients)
        //     {
        //         if (ingredient != null)
        //         {
        //             ingredient.gameObject.SetActive(false);
        //         }
        //     }
        // }
        
        
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.DoneMixing);
        }
        
        Debug.Log("Mixing complete!");

        mixedSpriteObject.SetActive(true);
        tempSpriteObject.enabled = false;
    }


    public void OnPlayerMixingInteraction(ToolType toolType)
    {
        if (canMix && !mixingComplete)
        {
            if (!isMixing)
            {
                StartMixing();
            }
        }
        else
        {
            Debug.Log("Cannot mix yet - need all ingredients or mixing already complete");
        }
    }

    public void OnPlayerMixingEnd()
    {
        EndMixing();
    }

    public bool IsValidIngredient(InteractiveObjectType ingredientType)
    {
        return requiredIngredients.Contains(ingredientType);
    }

    public bool CanMixNow()
    {
        return canMix && !mixingComplete;
    }
    
    public bool IsMixing()
    {
        return isMixing;
    }
    
    public bool IsMixingComplete()
    {
        return mixingComplete;
    }

    public MotionShape GetMixingMotion()
    {
        return mixingMotion;
    }
}