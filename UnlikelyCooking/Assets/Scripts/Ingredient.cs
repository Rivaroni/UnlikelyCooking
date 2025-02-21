using System.Collections.Generic;
using UnityEngine;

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

    private bool isBeingDropped = false;

    public override InteractableType Type
    {
        get { return InteractableType.Ingredient; }
    }

    protected override void Awake()
    {
        base.Awake();
    }
    public override bool CanInteract(ToolType currentTool)
    {
        Debug.Log("Current tool: " + currentTool);
        return data.validTools.Contains(currentTool);
    }

    public override void OnInteract()
    {
        Debug.Log("Ingredient picked up");
        KillTween();
  
        if (currentContainer != null)
        {
            currentContainer.RemoveIngredient(this);
        }
        isBeingDropped = false;
    }

    public override void OnInteractionEnd()
    {
        Debug.Log("Ingredient dropped");
        isBeingDropped = true;
        PlayDropAnimation();
    }

    protected override void OnDropAnimationComplete()
    {
        if (transform.parent != null && currentContainer == null)
        {
            transform.SetParent(null);
        }
        isBeingDropped = false;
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