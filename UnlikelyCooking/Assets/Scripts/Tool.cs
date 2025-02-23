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
    Tongs
}


public class Tool : InteractableHandler
{
    //[SerializeField] private ToolData data;

    private SpriteRenderer spriteRenderer;

    [SerializeField] private MotionShape toolMotion;
    [SerializeField] private ToolType toolType;
    //Don't think we need this since we can just use the tooltype in the interact of the food
    //[SerializeField] private bool canFlip;
    //[SerializeField] private bool canCut;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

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

    public override void OnInteract(ToolType heldTool)
    {
        Debug.Log("Tool picked up");
        col.enabled = false;
        spriteRenderer.sortingOrder += 10;
        PlayPickupAnimation();
    }

    public override void OnInteractionEnd(ToolType heldTool)
    {
        Debug.Log("Tool dropped");
        col.enabled = true;
        spriteRenderer.sortingOrder -= 10;
        PlayDropAnimation();
    }

    protected override void OnDropAnimationComplete()
    {
        PlayReturnAnimation();
    }

}
