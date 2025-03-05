using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;

public class Ingredient : InteractableHandler
{
    [SerializeField] protected IngredientData data;
    public SpriteData spriteData;
    protected Container currentContainer;
    public SpriteRenderer spriteRenderers;

    protected CookingHandler cookingHandler;

    protected bool isBeingDropped = false;
    private bool isCut = false;
    protected bool canInteract; // So you can't spam interact on a flipping object
    protected bool isReturning; // So you can't flip or interact with a moving object
    public bool ignoreHover = false;

    public bool useTargetPos = false;
    public Vector3 optionalTargetPos;

    public override InteractableType Type
    {
        get { return InteractableType.Ingredient; }
    }

    protected override void Awake()
    {
        base.Awake();
        cookingHandler = GetComponent<CookingHandler>();
        spriteRenderers = GetComponent<SpriteRenderer>();
        if (cookingHandler == null)
        {
        }
        canInteract = true;
    }

    public override void OnHoverEnter()
    {
        if(!isCut)
            UpdateSprite(true);
    }

    public override void OnHoverExit()
    {
        if(!isCut)
            UpdateSprite(false);
    }

    public override bool CanInteract(ToolType currentTool)
    {
        if (!canInteract)
        {
            //Debug.Log("Current ingrediant not currently interactable");
            return false;
        }

        switch (currentTool)
        {
            case ToolType.Hand:
                break;
            default:
                if (isReturning)
                    return false;
                break;
        }

        //        Debug.Log("Current tool: " + currentTool + " - can interact: " + data.validTools.Contains(currentTool));
        return data.validTools.Contains(currentTool);
    }

    public override void OnInteract(ToolType toolUsed)
    {
        // Debug.Log(data.ingredientName + " interacted with by " + toolUsed);
        switch (toolUsed) // Could switch to a dictionary with function values if this gets unreadable
        {
            case ToolType.Hand:
                OnHandInteraction();
                break;
            case ToolType.Knife:
                OnKnifeInteraction();
                break;
            case ToolType.Scissors:
                OnScissorsInteraction();
                break;
            case ToolType.Tongs:
                OnTongsInteraction();
                break;
            default:
                break;
        }
    }

    public virtual void OnHandInteraction()
    {
        //        Debug.Log("Ingredient picked up");
        col.enabled = false;
        KillTween();

        if (currentContainer != null)
        {
            currentContainer.RemoveIngredient(this);
        }

        if(data.pickupSound != null)
            AudioManager.Instance.PlaySoundEffect(data.pickupSound);
        PlayPickupAnimation();
        isBeingDropped = false;
        isReturning = false;
        spriteRenderer.sortingOrder += 10;
    }

    public virtual void OnKnifeInteraction()
    {

    }

    public virtual void OnScissorsInteraction()
    {
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Scissors);
        }

        if(cookingHandler.isCooked)
        {
            isCut = true;
            spriteRenderer.sprite = spriteData.cutSprite;
            EnableInteractions(false);
        }
        else
        {
            Debug.Log("Meat isnt cooked yet");
        }

 
    }

    public virtual void OnTongsInteraction()
    {
        KillTween();
        OnFlipStart();
        canInteract = false;
        //spriteRenderer.sortingOrder += 10; // might not need this

        Debug.Log("Ingredient flipped");
    }

    public override void OnInteractionEnd(ToolType toolUsed) // can also expand this like the on interact function
    {
        switch (toolUsed)
        {
            case ToolType.Hand:
                //    Debug.Log("Ingredient dropped");
                col.enabled = true;
                isBeingDropped = true;
                PlayDropAnimation();
                spriteRenderer.sortingOrder -= 10;
                if(data.dropSound != null)
                    AudioManager.Instance.PlaySoundEffect(data.dropSound);
                break;
            case ToolType.Knife:
                break;
            case ToolType.Scissors:
                break;
            case ToolType.Tongs:
                break;
            default:
                break;
        }
    }

    protected override void OnDropAnimationComplete()
    {
        if (transform.parent != null && currentContainer == null)
        {
            transform.SetParent(null);
        }
        isBeingDropped = false;

        if (currentContainer == null)
        {
            isReturning = true;
            if(useTargetPos)
                PlayReturnAnimationWithPos(optionalTargetPos);
            else
                PlayReturnAnimation();
        }
    }

    protected override void OnReturnAnimationComplete()
    {
        isReturning = false;
    }

    public virtual bool CanSetContainer()
    {
        return true;
    }

    public virtual void SetContainer(Container container)
    {
        currentContainer = container;
    }

    public Container GetContainer()
    {
        return currentContainer;
    }

    public bool IsBeingDropped()
    {
        return isBeingDropped;
    }

    public override void EnableInteractions(bool enable)
    {
        canInteract = enable;
    }

    protected void OnFlipStart() // probably should make the values a variable or get it from the interactable handler
    {
        KillTween();

        cookingHandler.HandleFlip();

        DG.Tweening.Sequence flipSequence = DOTween.Sequence();

        flipSequence.Append(transform.DOScaleX(1.1f, 0.15f)
            .SetEase(Ease.OutQuad));

        flipSequence.Append(transform.DOScaleX(1f, 0.15f).SetDelay(0.1f)
            .SetEase(Ease.OutQuad));

        //flipSequence.Insert(0, transform.DOScaleY(transform.localScale.y < 0 ? 1.1f : -1.1f, 0.15f).SetDelay(0.05f));
        //flipSequence.Insert(0.2f, transform.DOScaleY(transform.localScale.y < 0 ? 1f : -1f, 0.15f));

        flipSequence.Insert(0.1f, transform.DOScaleY(0, 0.1f).OnComplete(UpdateSprite));
        flipSequence.Insert(0.2f, transform.DOScaleY(1f, 0.1f));

        flipSequence.OnComplete(OnFlipEnd);
    }

    protected void OnFlipEnd()
    {
        canInteract = true;
        //spriteRenderer.sortingOrder -= 10;
    }

    public IngredientData GetIngredientData()
    {
        return data;
    }

    public void EnableIngredientSprite()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }
    }

    public override void UpdateSprite(bool doHover = false)
    {

        if(ignoreHover)
            return;
        if (cookingHandler.isBurned)
        {
            if (cookingHandler.isFlipped)
            {
                spriteRenderer.sprite = doHover ? data.sprites.flippedBurnedSpriteOutline : data.sprites.flippedBurnedSprite;
            }
            else
            {
                spriteRenderer.sprite = doHover ? data.sprites.burnedSprite : data.sprites.burnedSpriteOutline;
            }
        }
        else if (cookingHandler.isCooked)
        {
            if (cookingHandler.isFlipped)
            {

                spriteRenderer.sprite = doHover ? data.sprites.flippedCookedSpriteOutline : data.sprites.flippedCookedSprite;
            }
            else
            {
                spriteRenderer.sprite = doHover ? data.sprites.cookedSpriteOutline : data.sprites.cookedSprite;
            }
        }
        else if (cookingHandler.isTopSideCooked && !cookingHandler.isBottomSideCooked)
        {
            if (cookingHandler.isFlipped)
            {
                spriteRenderer.sprite = doHover ? data.sprites.defaultSpriteOutline : data.sprites.defaultSprite;
            }
            else
            {

                spriteRenderer.sprite = doHover ? data.sprites.flippedCookedSpriteOutline : data.sprites.flippedCookedSprite;

            }
        }
        else if (!cookingHandler.isTopSideCooked && cookingHandler.isBottomSideCooked)
        {
            if (cookingHandler.isFlipped)
            {
                spriteRenderer.sprite = doHover ? data.sprites.cookedSpriteOutline : data.sprites.cookedSprite;

            }
            else
            {

                spriteRenderer.sprite = doHover ? data.sprites.flippedRawSpriteOutline : data.sprites.flippedRawSprite;
            }
        }
        else
        {
            if (cookingHandler.isFlipped)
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