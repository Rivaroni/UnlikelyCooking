using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class IngrediantPacket : Ingredient
{
    public bool isOpen;
    private bool isEmpty;
    public ToolType validToolType = ToolType.Scissors;

    public override bool CanInteract(ToolType currentTool)
    {
        if (isOpen && currentTool == validToolType)
            return false;
        else if (!isOpen && currentTool == validToolType)
            return true;

        return base.CanInteract(currentTool);
    }

    public override void OnInteract(ToolType toolUsed)
    {
//        Debug.Log(data.ingredientName + " interacted with by " + toolUsed);
        switch (toolUsed) // Could switch to a dictionary with function values if this gets unreadable
        {
            case ToolType.Hand:
                OnHandInteraction();
                break;
            case ToolType.Knife:
                OnScissorsInteraction();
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

    public override bool CanSetContainer()
    {
        if(!isOpen)
            DialogueManager.Instance?.PlayErrorDialogue(RecipeInteractionType.MustOpen, InteractiveObjectType.VeggiePacket);
        return isOpen;
    }

    public override void SetContainer(Container container)
    {
        currentContainer = container;
        canInteract = false;
        spriteRenderer.sprite = data.sprites.emptySprite;
        isEmpty = true;
        PlayDropAnimation();
    }

    protected override void OnDropAnimationComplete()
    {
        if (transform.parent != null && currentContainer == null)
        {
            transform.SetParent(null);
        }
        isBeingDropped = false;

        PlayReturnAnimation();
    }

    public override void OnScissorsInteraction()
    {
        isOpen = true;
        transform.DOScale(1.05f, 0.2f);
        transform.DOScale(1f, 0.2f).SetDelay(0.2f);
        spriteRenderer.sprite = data.sprites.cutSprite;
    }

    public override void UpdateSprite(bool doHover = false)
    {
        if (isEmpty)
            return;

        if(isOpen)
        {
            spriteRenderer.sprite = doHover ? data.sprites.cutSpriteOutline : data.sprites.cutSprite;
        }else
        {
            spriteRenderer.sprite = doHover ? data.sprites.defaultSpriteOutline : data.sprites.defaultSprite;
        }
    }
}
