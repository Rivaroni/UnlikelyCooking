using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Packet : InteractableHandler
{
    //Should replace some of this stuff with a general scriptable object for sprites, probably should use a dictionary, maybe we use the free serialized dictionaries
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite hoveredSprite;
    [SerializeField] private Sprite cutSpriteOutline;

    public Sprite cutSprite;
    public Sprite emptySprite;
    public Vector3 moveOnOpen;
    public GameObject heldIngredient;
    public SpriteRenderer sprite;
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

        sprite.sprite = isCut ? cutSpriteOutline : hoveredSprite;
    }

    public override void OnHoverExit()
    {
        if (isPulled)
            return;

        sprite.sprite = isCut ? cutSprite : normalSprite;
    }

    private void OnCut()
    {
        // Add this to check to most functions to see if this action will progress the current quest
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Scissors);
        }

        isCut = true;
        sprite.sprite = cutSprite;
        transform.DOScale(1.05f, 0.2f);
        transform.DOScale(1f, 0.2f).SetDelay(0.2f);
    }

    private void OnPullOut()
    {
        sprite.sortingOrder -= 1;
        heldIngredient.SetActive(true);
        heldIngredient.transform.parent = null;
        heldIngredient.transform.DOMove(heldIngredient.transform.position + moveOnOpen, 0.25f);

        heldIngredient.transform.DOScale(1.051f, 0.15f);
        heldIngredient.transform.DOScale(1f, 0.15f).SetDelay(0.15f);

        transform.DOScale(1.051f, 0.2f);
        transform.DOScale(1f, 0.2f).SetDelay(0.2f);

        col.enabled = false;
        isPulled = true;
        sprite.sprite = emptySprite;
    }

    public override void OnInteractionEnd(ToolType toolUsed)
    {
        throw new System.NotImplementedException();
    }
}
