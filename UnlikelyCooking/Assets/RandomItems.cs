using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomItems : Ingredient
{
    private LayerMask interactionLayer;
    public bool doEvent;
    public UnityEngine.Events.UnityEvent eventToDo;

    protected override void Start()
    {
        base.Start();
        interactionLayer = LayerMask.NameToLayer("Interactable");
        Vector3 pos = transform.position;
        pos.z = 500 - (spriteRenderer.sortingOrder * 0.01f);
        transform.position = pos;
    }

    public override void OnHandInteraction()
    {
        if(doEvent)
        {
            eventToDo.Invoke();
            canInteract = false;
            return;
        }

        //        Debug.Log("Ingredient picked up");
        col.enabled = false;
        KillTween();

        if (currentContainer != null)
        {
            currentContainer.RemoveIngredient(this);
        }

        PlayPickupAnimation();
        isBeingDropped = false;
        isReturning = false;
        spriteRenderer.sortingOrder = SuitcaseManager.Instance.GetNextSortingOrder();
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
            isReturning = false;
            //PlayReturnAnimation();
        }

        Vector3 pos = transform.position;
        pos.z = 500 - Time.timeSinceLevelLoad;
        transform.position = pos;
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

    public override void OnHoverEnter()
    {
        spriteRenderer.sprite = spriteData.defaultSpriteOutline;
    }

    public override void OnHoverExit()
    {
        spriteRenderer.sprite = spriteData.defaultSprite;
    }
}
