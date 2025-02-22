using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[CreateAssetMenu(fileName = "IngredientData", menuName = "Cooking/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string ingredientName;
    public Sprite rawSprite;
    public Sprite cookedSprite;
    public float cookTime = 5f;
    public bool requiresFlipping = false;
    public List<ToolType> validTools;
    public AudioClip pickupSound;
    public AudioClip dropSound;
}

public class Ingredient : InteractableHandler
{
    [SerializeField] private IngredientData data;
    private Container currentContainer;
    private SpriteRenderer spriteRenderer;

    private bool isBeingDropped = false;

    public override InteractableType Type
    {
        get { return InteractableType.Ingredient; }
    }

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public override bool CanInteract(ToolType currentTool)
    {
        Debug.Log("Current tool: " + currentTool + " - can interact: " + data.validTools.Contains(currentTool));
        return data.validTools.Contains(currentTool);
    }

    public override void OnInteract(ToolType toolUsed)
    {
        Debug.Log(data.ingredientName + " interacted with by " + toolUsed);
        if(toolUsed == ToolType.Hand)
        {
            Debug.Log("Ingredient picked up");
            col.enabled = false;
            KillTween();

            if (currentContainer != null)
            {
                currentContainer.RemoveIngredient(this);
            }
            PlayPickupAnimation();
            isBeingDropped = false;
            spriteRenderer.sortingOrder += 10;
        }
    }

    public override void OnInteractionEnd(ToolType toolUsed)
    {
        if (toolUsed == ToolType.Hand)
        {
            Debug.Log("Ingredient dropped");
            col.enabled = true;
            isBeingDropped = true;
            PlayDropAnimation();
            spriteRenderer.sortingOrder -= 10;
        }
    }

    protected override void OnDropAnimationComplete()
    {
        if (transform.parent != null && currentContainer == null)
        {
            transform.SetParent(null);
        }
        isBeingDropped = false;

        if(currentContainer == null)
        {
            PlayReturnAnimation();
        }
    }

    public void SetContainer(Container container)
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
}