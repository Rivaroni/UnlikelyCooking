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
    public AudioClip useSound, endUseSound, pickupSound, dropSound;
    //Should replace some of this stuff with a general scriptable object for sprites
    [SerializeField] protected SpriteData sprites;
    [SerializeField] private MotionShape toolMotion;
    [SerializeField] private ToolType toolType;
    protected bool isReturning;
    protected bool isHeld;

    private bool inUse;
    private float pickedUpBufferSFX;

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

    private void Update()
    {
        pickedUpBufferSFX -= Time.deltaTime;
    }

    public virtual void OnUseStart()
    {
        if(pickedUpBufferSFX < 0 && !inUse)
            AudioManager.Instance.QueClip(useSound, gameObject.name, 0.1f);

        spriteRenderer.sprite = sprites.usingToolSprite;
        inUse = true;
    }

    public virtual void OnUseEnd()
    {
        if(inUse)
            AudioManager.Instance.QueClip(endUseSound, gameObject.name, 0.1f);

        spriteRenderer.sprite = sprites.defaultSprite;
        inUse = false;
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
        AudioManager.Instance.PlayAndBlockClip(pickupSound, gameObject.name, 0.1f);

        pickedUpBufferSFX = 0.1f;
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
        AudioManager.Instance.QueClip(dropSound, gameObject.name, 0.1f);

        pickedUpBufferSFX = 0.1f;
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
