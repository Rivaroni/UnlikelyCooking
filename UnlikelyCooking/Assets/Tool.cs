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

public class Tool : InteractableHandler
{
    //[SerializeField] private ToolData data;

    private Vector3 originalPosition;
    private SpriteRenderer spriteRenderer;

    [SerializeField] private ToolType toolType;
    [SerializeField] private bool canFlip;
    [SerializeField] private bool canCut;

    private void Start()
    {
        originalPosition = transform.position;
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

    public override void OnInteract(ToolType heldTool)
    {
        Debug.Log("Tool picked up");
        col.enabled = false;
        PlayPickupAnimation();
        spriteRenderer.sortingOrder += 10;
    }

    public override void OnInteractionEnd(ToolType heldTool)
    {
        Debug.Log("Tool dropped");
        col.enabled = false;
        PlayDropAnimation();
        spriteRenderer.sortingOrder -= 10;
    }

    protected override void OnDropAnimationComplete()
    {
        transform.DOMove(originalPosition, 1f).SetEase(Ease.OutQuad);
    }

}
