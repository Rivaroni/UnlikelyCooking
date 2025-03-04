using UnityEngine;

public class SpreadedIngredient : Tool
{
    public Sprite heldSprite;
    private bool isHeld = false;
    private bool isReturning = false;
    private bool canInteract = true;
    private bool hasBeenUsed = false;
    public ParticleSystem usingParticles;

    public override bool CanInteract(ToolType currentTool)
    {
        if (hasBeenUsed)
            return false;
            
        return base.CanInteract(currentTool);
    }

    public override void OnInteract(ToolType heldTool)
    {
        if(!canInteract) return;
        base.OnInteract(heldTool);
        spriteRenderer.sprite = heldSprite;
        isHeld = true;
    }

    public override void OnUseStart()
    {
        spriteRenderer.sprite = sprites.usingToolSprite;

        if (usingParticles != null)
            usingParticles.Play();
    }

    public override void OnUseEnd()
    {
        spriteRenderer.sprite = sprites.usingToolSprite;

        if (usingParticles != null)
            usingParticles.Stop(false, ParticleSystemStopBehavior.StopEmitting);
    }

    public void OnSpread(GameObject target)
    {
        Container container = target.GetComponent<Container>();
        if(container != null)
        {
            bool isValid = container.AddSpread(gameObject);
            if (isValid)
            {
                hasBeenUsed = true;
                canInteract = false;
            }
            return;
        }
        
        IngrediantSpreader spreader = target.GetComponent<IngrediantSpreader>();
        if(spreader != null)
        {
            bool isValid = spreader.ReceiveSpread(this);
            if (isValid)
            {
                hasBeenUsed = true;
                canInteract = false;
            }
            return;
        }
        
        Debug.Log("Target cannot receive spread: " + target.name);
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
        
        if (hasBeenUsed)
        {
            col.enabled = false;
        }
    }

    public override void OnHoverEnter()
    {
        if(!isReturning && !isHeld && !hasBeenUsed)
            spriteRenderer.sprite = sprites.defaultSpriteOutline;
    }

    public override void OnHoverExit()
    {
        if(!isReturning && !isHeld && !hasBeenUsed)
            spriteRenderer.sprite = sprites.defaultSprite;
    }
}