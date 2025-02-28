using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpreadedIngredient : Tool
{
    public Sprite heldSprite;

    public override void OnInteract(ToolType heldTool)
    {
        base.OnInteract(heldTool);
        spriteRenderer.sprite = heldSprite;       
    }

    public override void OnUseEnd()
    {
        spriteRenderer.sprite = sprites.usingToolSprite;
    }

    public override void OnInteractionEnd(ToolType heldTool)
    {
        base.OnInteractionEnd(heldTool);
        spriteRenderer.sprite = heldSprite;
        isReturning = true;
    }

    protected override void OnReturnAnimationComplete()
    {
        base.OnReturnAnimationComplete();
        spriteRenderer.sprite = sprites.defaultSprite;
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
