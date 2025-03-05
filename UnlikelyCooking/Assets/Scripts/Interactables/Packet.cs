using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Packet : InteractableHandler
{
    public AudioClip cutSfx, pulloutSfx;
    public SpriteData spriteData;
    public Vector3[] moveOnOpen;
    public GameObject[] heldIngredients;
    private bool isCut;
    private bool isPulled;

    public override InteractableType Type
    {
        get { return InteractableType.Packet; }
    }

    public override bool CanInteract(ToolType currentTool)
    {
        if (isCut)
            return currentTool == ToolType.Hand;
        else
            return currentTool == ToolType.Scissors;
            // return currentTool == ToolType.Scissors || currentTool == ToolType.Hand; Do want to let the player pick it up even if for no use case
            // should probably change being pickupable to an interface maybe then, not that important
    }

    public override void OnInteract(ToolType toolUsed)
    {
        switch (toolUsed)
        {
            case ToolType.Hand:
                if(isCut)
                {
                    OnPullOut();
                }else
                {
                    //if we implement the picking up
                }
                break;
            case ToolType.Scissors:
                if(!isCut)
                {
                    OnCut();
                }
                break;
            default:
                break;
        }
    }

    public override void OnHoverEnter()
    {
        if (isPulled)
            return;

        spriteRenderer.sprite = isCut ? spriteData.cutSpriteOutline : spriteData.defaultSpriteOutline;
    }

    public override void OnHoverExit()
    {
        if (isPulled)
            return;

        spriteRenderer.sprite = isCut ? spriteData.cutSprite : spriteData.defaultSprite;
    }

    private void OnCut()
    {
        // Add this to check to most functions to see if this action will progress the current quest
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Scissors);
        }

        isCut = true;
        spriteRenderer.sprite = spriteData.cutSprite;
        transform.DOScale(1.05f, 0.2f);

        transform.DOScale(1f, 0.2f).SetDelay(0.2f);

        AudioManager.Instance.PlaySoundEffect(cutSfx);
        if (!spriteData.canOpen)
        {
            transform.DOKill();
            OnPullOut();
        }
    }

    private void OnPullOut()
    {
        spriteRenderer.sortingOrder -= 1;
        for (int i = 0; i < heldIngredients.Length; i++)
        {
            InteractableHandler interactable = heldIngredients[i].GetComponent<InteractableHandler>();
            heldIngredients[i].SetActive(true);
            interactable.EnableInteractions(false);

            heldIngredients[i].GetComponent<SpriteRenderer>().sortingOrder = i;
            heldIngredients[i].transform.parent = null;
            heldIngredients[i].transform.DOMove(heldIngredients[i].transform.position + moveOnOpen[i], 0.25f).OnComplete(interactable.SetOriginalPosition);
                
            heldIngredients[i].transform.DOScale(1.051f, 0.15f);
            heldIngredients[i].transform.DOScale(1f, 0.15f).SetDelay(0.15f);
        }

        transform.DOScale(1.051f, 0.2f);
        transform.DOScale(1f, 0.2f).SetDelay(0.2f);

        col.enabled = false;
        isPulled = true;
        spriteRenderer.sprite = spriteData.emptySprite;

        if(spriteData.canOpen)
        {
            AudioManager.Instance.PlaySoundEffect(pulloutSfx);
        }
    }

    public override void OnInteractionEnd(ToolType toolUsed)
    {
        throw new System.NotImplementedException();
    }
}
