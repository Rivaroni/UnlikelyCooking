using UnityEngine;
using DG.Tweening;

public enum InteractableType
{
    Ingredient,
    Container,
    Cookbook,
    Memory,
    Tool
}

public interface IInteractable
{
    InteractableType Type { get; }
    bool CanInteract(ToolType currentTool);
    void OnInteract();
    void OnInteractionEnd();
}

public abstract class InteractableHandler : MonoBehaviour, IInteractable
{
    private float hoverScale = 1.1f;
    private float scaleDuration = 0.15f;
    private float dropScaleFactor = 0.95f;
    private float dropDuration = 0.35f;

    private Vector3 originalScale;
    private Tween currentScaleTween;
    private Vector3 originalWorldScale;
    private Transform originalParent;

    protected virtual void Awake()
    {
        originalScale = transform.localScale;
        originalWorldScale = transform.lossyScale;
        originalParent = transform.parent;
    }

    public abstract InteractableType Type { get; }
    public abstract bool CanInteract(ToolType currentTool);
    public abstract void OnInteract();
    public abstract void OnInteractionEnd();

    protected virtual void OnDropAnimationComplete(){}

    public void OnHoverEnter()
    {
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
    }

    public void OnHoverExit()
    {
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
            .SetEase(Ease.OutQuad);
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
        if (transform.parent != originalParent)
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
}
