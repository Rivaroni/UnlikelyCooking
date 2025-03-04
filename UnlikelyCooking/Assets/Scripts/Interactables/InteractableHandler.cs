using UnityEngine;
using DG.Tweening;

public enum InteractableType
{
    Ingredient,
    Container,
    Cookbook,
    Memory,
    Tool,
    ApplianceGadget,
    Packet
}

public interface IInteractable
{
    InteractableType Type { get; }
    bool CanInteract(ToolType currentTool);
    void OnInteract(ToolType toolUsed);
    void OnInteractionEnd(ToolType toolUsed);
    GameObject GetObject();
}

public abstract class InteractableHandler : MonoBehaviour, IInteractable
{
    private float pickupScale = 1.1f;
    private float scaleDuration = 0.15f;
    private float dropScaleFactor = 0.95f;
    private float dropDuration = 0.35f;

    private Vector3 originalScale;
    private Tween currentScaleTween;
    private Tween currentPosTween;
    private Vector3 originalWorldScale;
    private Transform originalParent;

    protected SpriteRenderer spriteRenderer;
    protected Collider2D col;
    protected Vector3 originalPosition;

    protected InteractionValidator interactionValidator;

    protected virtual void Awake()
    {
        originalScale = transform.localScale;
        originalWorldScale = transform.lossyScale;
        originalParent = transform.parent;
        originalPosition = transform.position;

        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    protected virtual void Start()
    {
        interactionValidator = FindObjectOfType<InteractionValidator>();
    }

    public abstract InteractableType Type { get; }
    public virtual GameObject GetObject() { return gameObject; }
    public abstract bool CanInteract(ToolType currentTool);
    public abstract void OnInteract(ToolType toolUsed);

    public abstract void OnInteractionEnd(ToolType toolUsed);

    protected virtual void OnDropAnimationComplete() { }

    protected virtual void OnReturnAnimationComplete() { }

    public virtual void OnHoverEnter()
    {
        /* I think scaling should be done when picked up 
         * I'm thinking we change it to one of the following:
         * outline
         * highlight
         * wiggle/shake rotation
         * scale but smaller than picked up scale
        Ingredient ingredient = this as Ingredient;
        if(ingredient != null)
        {
            if(ingredient.IsBeingDropped())
            {
                return;
            }
        }
        if(currentScaleTween != null)
        {
            currentScaleTween.Kill();
        }

        Vector3 targetScale;
        if (transform.parent != originalParent)
        {
            targetScale = Vector3.Scale(transform.localScale, Vector3.one * hoverScale);
        }
        else
        {
            targetScale = originalScale * hoverScale;
        }

        currentScaleTween = transform.DOScale(targetScale, scaleDuration)
            .SetEase(Ease.OutQuad);
        */
    }

    public virtual void OnHoverExit()
    {
        /* Changing the scaling to be based off picking up and dropping
        Ingredient ingredient = this as Ingredient;
        if (ingredient != null)
        {
            if (ingredient.IsBeingDropped())
            {
                return;
            }
        }

        if (currentScaleTween != null)
        {
            currentScaleTween.Kill();
        }

        Vector3 returnScale;
        if (transform.parent != originalParent)
        {
            returnScale = AdjustScaleForNewParent(originalWorldScale);
        }
        else
        {
            returnScale = originalScale;
        }

        currentScaleTween = transform.DOScale(returnScale, scaleDuration)
            .SetEase(Ease.OutQuad)*/

    }

    private void OnDestroy()
    {
        if (currentScaleTween != null)
        {
            currentScaleTween.Kill();
        }
    }

    public void KillTween()
    {
        if (currentScaleTween != null)
        {
            currentScaleTween.Kill();
        }
    }

    protected void PlayDropAnimation()
    {
        if (currentScaleTween != null)
        {
            currentScaleTween.Kill();
        }

        Vector3 currentScale = originalScale;
        if (transform.parent != originalParent && transform.parent != null)
        {
            currentScale = AdjustScaleForNewParent(originalWorldScale);
        }
        Vector3 dropScale = currentScale * dropScaleFactor;

        Sequence dropSequence = DOTween.Sequence();

        Tween shrinkTween = transform.DOScale(dropScale, dropDuration * 0.5f)
            .SetEase(Ease.OutQuad);
        dropSequence.Append(shrinkTween);

        Tween growTween = transform.DOScale(currentScale, dropDuration * 0.5f)
            .SetEase(Ease.OutBounce);
        dropSequence.Append(growTween);

        dropSequence.OnComplete(OnDropAnimationComplete);

        currentScaleTween = dropSequence;
    }

    protected void PlayPickupAnimation()
    {
        if (currentScaleTween != null)
        {
            currentScaleTween.Kill();
        }

        if (currentPosTween != null)
        {
            currentPosTween.Kill();
        }

        Vector3 targetScale;
        if (transform.parent != originalParent)
        {
            targetScale = Vector3.Scale(transform.localScale, Vector3.one * pickupScale);
        }
        else
        {
            targetScale = originalScale * pickupScale;
        }

        currentScaleTween = transform.DOScale(targetScale, scaleDuration)
            .SetEase(Ease.OutQuad);
    }

    public void PlayReturnAnimation()
    {
        if (currentPosTween != null)   
        {
            currentPosTween.Kill();
        }

        Sequence returnSequence = DOTween.Sequence();

        returnSequence.Append(transform.DOMove(originalPosition, 1f).SetEase(Ease.OutQuad));

        returnSequence.OnComplete(OnReturnAnimationComplete);

        currentPosTween = returnSequence;
    }

    public void PlayReturnAnimationWithPos(Vector3 targetPos)
    {
        if (currentPosTween != null)   
        {
            currentPosTween.Kill();
        }

        Sequence returnSequence = DOTween.Sequence();

        returnSequence.Append(transform.DOMove(targetPos, 1f).SetEase(Ease.OutQuad));

        returnSequence.OnComplete(OnReturnAnimationComplete);

        currentPosTween = returnSequence;
    }

    public void PlayReturnAnimation(float duration)
    {
        if (currentPosTween != null)   
        {
            currentPosTween.Kill();
        }

        Sequence returnSequence = DOTween.Sequence();

        returnSequence.Append(transform.DOMove(originalPosition, duration).SetEase(Ease.OutQuad));

        returnSequence.OnComplete(OnReturnAnimationComplete);

        currentPosTween = returnSequence;
    }

    private Vector3 AdjustScaleForNewParent(Vector3 targetWorldScale)
    {
        Vector3 parentWorldScale = transform.parent.lossyScale;
        return new Vector3(
            targetWorldScale.x / parentWorldScale.x,
            targetWorldScale.y / parentWorldScale.y,
            targetWorldScale.z / parentWorldScale.z
        );
    }

    public void OnParentChanged()
    {
        if (transform.parent != originalParent)
        {
            transform.localScale = AdjustScaleForNewParent(originalWorldScale);
        }
    }

    public void SetOriginalPosition()
    {
        originalPosition = transform.position;
        EnableInteractions(true);
    }

    public void UpdateSprite()
    {
        UpdateSprite(false);
    }

    public virtual void UpdateSprite(bool doHover = false)
    {

    }

    public virtual void EnableInteractions(bool enable)
    {

    }
}
