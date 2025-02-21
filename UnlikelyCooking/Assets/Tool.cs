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

    public override void OnInteract()
    {
        Debug.Log("Tool picked up");
        spriteRenderer.sortingOrder += 10;
    }

    public override void OnInteractionEnd()
    {
        Debug.Log("Tool dropped");
        PlayDropAnimation();
        spriteRenderer.sortingOrder -= 10;
    }

    protected override void OnDropAnimationComplete()
    {
        transform.DOMove(originalPosition, 1f).SetEase(Ease.OutQuad);
    }

}
