using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CookingHandler : MonoBehaviour
{
    public AudioSource cookingSource;
    public AudioClip cookClip;

    private Ingredient ingredient;
    private IngredientData data;
    private SpriteRenderer spriteRenderer;

    public bool canCook;
    public bool isFlipped;
    public bool isCooked;
    public bool isTopSideCooked;
    public bool isBottomSideCooked;
    public bool isBurned;
    private float currentCookTime;
    private float burnTimer;

    private InteractionValidator interactionValidator;

    private void Awake()
    {
        ingredient = GetComponent<Ingredient>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        interactionValidator = FindObjectOfType<InteractionValidator>();

        if(ingredient != null)
        {
            data = ingredient.GetIngredientData();
        }
        else
        {
            Debug.LogError("Ingredient component not found on the object.");
        }
    }

    private void Update()
    {
        Container container = ingredient.GetContainer();
        if (container != null && !isBurned)
        {
            float containerTemperature = container.GetTemperature();
            if (containerTemperature >= data.minCookTemperature)
            {
                CookIngredient(containerTemperature);
            }
        }

        if(cookingSource != null)
            cookingSource.volume = Mathf.Clamp01(cookingSource.volume -= Time.deltaTime);
    }

    private void CookIngredient(float containerTemperature)
    {
        if (!canCook)
            return;

        if (cookingSource != null)
            cookingSource.volume = 1;

        if (
            (!data.requiresFlipping && !isCooked) || 
            (data.requiresFlipping && ((isFlipped && !isTopSideCooked) || (!isFlipped && !isBottomSideCooked))))
        {
            currentCookTime += Time.deltaTime;

            Debug.Log($"Cooking {data.ingredientName} - Time: {currentCookTime:F1}/{data.cookTime}");

            if(currentCookTime >= data.cookTime)
            {
                if(data.requiresFlipping)
                {
                    if(isFlipped)
                    {
                        isTopSideCooked = true;
                        ingredient.EnableInteractions(true);
                        Debug.Log($"{data.ingredientName} top side cooked!");
                        AudioManager.Instance.PlaySoundEffect(cookClip);
                        ingredient.UpdateSprite();
                    }
                    else
                    {
                        isBottomSideCooked = true;
                        ingredient.EnableInteractions(true);
                        Debug.Log($"{data.ingredientName} bottom side cooked!");
                        ingredient.UpdateSprite();
                        AudioManager.Instance.PlaySoundEffect(cookClip);
                    }
                }
                else
                {
                    OnFullyCooked();
                }

                if(isTopSideCooked && isBottomSideCooked)
                {
                    OnFullyCooked();
                }
            }
        }

         // Burn logic
        if(currentCookTime >= data.cookTime)
        {
            burnTimer += Time.deltaTime;
            if(burnTimer >= data.burnThreshold)
            {
                OnBurned();
            }
            else
            {
                Debug.Log($"{data.ingredientName} is burning! Time: {burnTimer:F1}/{data.burnThreshold}");
            }
        }
    }

    private void OnFullyCooked()
    {
        isCooked = true;
        Debug.Log($"{data.ingredientName} is fully cooked!");
        ingredient.UpdateSprite();

        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Cooked);
        }

        ingredient.EnableInteractions(true);
    }

    private void OnBurned()
    {
        isBurned = true;
        Debug.Log($"{data.ingredientName} is burned!");
        ingredient.UpdateSprite();

        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Burned);
        }
    }

    public void HandleFlip()
    {
        isFlipped = !isFlipped;

        if(!isCooked && data.requiresFlipping)
        {
            // Reset cook time for new side, we can keep track of previous cook time if we wanted
            currentCookTime = 0f;
            burnTimer = 0f;
        }

        //ingredient.UpdateSprite();
    }

    public void ResetCooking()
    {
        currentCookTime = 0f;
        burnTimer = 0f;
        isCooked = false;
        isBurned = false;
        isTopSideCooked = false;
        isBottomSideCooked = false;
        isFlipped = false;
        ingredient.UpdateSprite();
    }
}
