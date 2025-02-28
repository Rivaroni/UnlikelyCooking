using UnityEngine;

public class SpreadedIngredient : Tool
{
    public Sprite heldSprite;
    private bool isHeld = false;
    private bool isReturning = false;

    public override void OnInteract(ToolType heldTool)
    {
        base.OnInteract(heldTool);
        spriteRenderer.sprite = heldSprite;
        isHeld = true;
    }

    public override void OnUseStart()
    {
        spriteRenderer.sprite = sprites.usingToolSprite;
    }

    public override void OnUseEnd()
    {
        spriteRenderer.sprite = sprites.usingToolSprite;
    }

    public void OnSpread(GameObject target)
    {
        InteractionValidator validator = FindObjectOfType<InteractionValidator>();
        if (validator != null)
        {
            validator.ValidateInteraction(gameObject, RecipeInteractionType.Spread);
        }
    }

    public override void OnInteractionEnd(ToolType heldTool)
    {
        base.OnInteractionEnd(heldTool);
        spriteRenderer.sprite = heldSprite;
        isReturning = true;
        isHeld = false;
    }

    protected override void OnReturnAnimationComplete()
    {
        base.OnReturnAnimationComplete();
        spriteRenderer.sprite = sprites.defaultSprite;
        isReturning = false;
    }

    public override void OnHoverEnter()
    {
        if(!isReturning && !isHeld)
            spriteRenderer.sprite = sprites.defaultSpriteOutline;
    }

    public override void OnHoverExit()
    {
        if(!isReturning && !isHeld)
            spriteRenderer.sprite = sprites.defaultSprite;
    }
}