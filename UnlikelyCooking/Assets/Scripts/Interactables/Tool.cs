using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

/* IDK IF WE NEED SCRIPTABLE OBJECTS FOR TOOLS HONESTLY 
[CreateAssetMenu(fileName = "ToolData", menuName = "Cooking/Tool")]
public class ToolData : ScriptableObject
{
    public string toolName;
    public Sprite toolSprite;
    public ToolType toolType;
    public AudioClip pickupSound;
    public AudioClip dropSound;
}*/

public enum ToolType
{
    Hand,
    Knife,
    Scissors,
    Tongs,
    Spoon,
    Butter,
    Garlic,
    MasaDough,
    Lemon,
    Alcohol,
}

public class Tool : InteractableHandler
{
    //[SerializeField] private ToolData data;

    //Should replace some of this stuff with a general scriptable object for sprites
    [SerializeField] protected SpriteData sprites;
    [SerializeField] private MotionShape toolMotion;
    [SerializeField] private ToolType toolType;
    protected bool isReturning;
    protected bool isHeld;
    //Don't think we need this since we can just use the tooltype in the interact of the food
    //[SerializeField] private bool canFlip;
    //[SerializeField] private bool canCut;

    public bool useTargetPos = false;
    public Vector3 optionalTargetPos;

    protected override void Start()
    {
        base.Start();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public virtual void OnUseStart()
    {
        spriteRenderer.sprite = sprites.usingToolSprite;
    }

    public virtual void OnUseEnd()
    {
        spriteRenderer.sprite = sprites.defaultSprite;
    }

    public override InteractableType Type
    {
        get { return InteractableType.Tool; }
    }

    public override bool CanInteract(ToolType currentTool)
    {
        return currentTool == ToolType.Hand;
    }

    public ToolType GetToolType()
    {
        return toolType;
    }

    public MotionShape GetMotionShape()
    {
        return toolMotion;
    }

    public override void OnHoverEnter()
    {
        spriteRenderer.sprite = sprites.defaultSpriteOutline;
    }

    public override void OnHoverExit()
    {
        spriteRenderer.sprite = sprites.defaultSprite;
    }

    public override void OnInteract(ToolType heldTool)
    {
        Debug.Log("Tool picked up");
        spriteRenderer.sprite = sprites.defaultSprite;
        col.enabled = false;
        spriteRenderer.sortingOrder += 10;
        if(useTargetPos)
            SetOriginalPosition();
        PlayPickupAnimation();
        isHeld = true;
    }

    public override void OnInteractionEnd(ToolType heldTool)
    {
        Debug.Log("Tool dropped");
        col.enabled = true;
        spriteRenderer.sortingOrder -= 10;
        spriteRenderer.sprite = sprites.defaultSpriteOutline;

        PlayDropAnimation();
        isHeld = false;
    }

    protected override void OnDropAnimationComplete()
    {
        PlayReturnAnimation();
        isReturning = true;
    }

    protected override void OnReturnAnimationComplete()
    {
        base.OnReturnAnimationComplete();
        isReturning = false;
    }
}
