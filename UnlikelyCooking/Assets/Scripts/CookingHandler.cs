using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CookingHandler : MonoBehaviour
{
    private Ingredient ingredient;
    private IngredientData data;
    private SpriteRenderer spriteRenderer;

    public bool isFlipped;
    public bool isCooked;
    private bool isTopSideCooked;
    private bool isBottomSideCooked;
    private bool isBurned;
    private float currentCookTime;
    private float burnTimer;

    private void Awake()
    {
        ingredient = GetComponent<Ingredient>();
        spriteRenderer = GetComponent<SpriteRenderer>();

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
    }

    private void CookIngredient(float containerTemperature)
    {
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
                        Debug.Log($"{data.ingredientName} top side cooked!");
                        UpdateSprite();
                    }
                    else
                    {
                        isBottomSideCooked = true;
                        Debug.Log($"{data.ingredientName} bottom side cooked!");
                        UpdateSprite();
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
        UpdateSprite();
    }

    private void OnBurned()
    {
        isBurned = true;
        Debug.Log($"{data.ingredientName} is burned!");
        UpdateSprite();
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

        //UpdateSprite();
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
        UpdateSprite();
    }

    public void UpdateSprite()
    {
        UpdateSprite();
    }

    public void UpdateSprite(bool doHover = false)
    {
        if(isBurned)
        {
            if (isFlipped)
            {
                spriteRenderer.sprite = doHover ? data.sprites.flippedBurnedSpriteOutline : data.sprites.flippedBurnedSprite;
            }
            else
            {
                spriteRenderer.sprite = doHover ? data.sprites.burnedSprite : data.sprites.burnedSpriteOutline;
            }
        }else if(isCooked)
        {
            if(isFlipped)
            {

                spriteRenderer.sprite = doHover ? data.sprites.flippedCookedSpriteOutline : data.sprites.flippedCookedSprite;
            }else
            {
                spriteRenderer.sprite = doHover ? data.sprites.cookedSpriteOutline : data.sprites.cookedSprite;
            }
        }else
        {
            if(isFlipped)
            {
                spriteRenderer.sprite = doHover ? data.sprites.flippedRawSpriteOutline : data.sprites.flippedRawSprite;
            }
            else
            {
                spriteRenderer.sprite = doHover ? data.sprites.defaultSpriteOutline : data.sprites.defaultSprite;
            }
        }

    }
}
