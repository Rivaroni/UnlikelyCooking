using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Packet : InteractableHandler
{
    public Sprite cutSprite;
    public Vector3 moveOnOpen;
    public bool isCut;
    public GameObject heldIngredient;
    public SpriteRenderer sprite;

    public override InteractableType Type
    {
        get { return InteractableType.Packet; }
    }

    public override bool CanInteract(ToolType currentTool)
    {
        return currentTool == ToolType.Hand || currentTool == ToolType.Scissors;
    }

    public override void OnInteract(ToolType toolUsed)
    {
        switch (toolUsed)
        {
            case ToolType.Hand:
                if(isCut)
                {
                    OnPullOut();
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

    private void OnCut()
    {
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
    }

    public override void OnInteractionEnd(ToolType toolUsed)
    {
        throw new System.NotImplementedException();
    }
}
