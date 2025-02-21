using UnityEngine;
using DG.Tweening;

public enum InteractableType
{
    Ingredient,
    Container,
    Cookbook,
    Memory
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

    private Vector3 originalScale;
    private Tween currentScaleTween;

    protected virtual void Awake()
    {
        originalScale = transform.localScale;
    }

    public abstract InteractableType Type { get; }
    public abstract bool CanInteract(ToolType currentTool);
    public abstract void OnInteract();
    public abstract void OnInteractionEnd();

    public void OnHoverEnter()
    {
        currentScaleTween?.Kill();
        currentScaleTween = transform.DOScale(originalScale * hoverScale, scaleDuration)
            .SetEase(Ease.OutQuad);
    }

    public void OnHoverExit()
    {
        currentScaleTween?.Kill();
        currentScaleTween = transform.DOScale(originalScale, scaleDuration)
            .SetEase(Ease.OutQuad);
    }

    private void OnDestroy()
    {
        currentScaleTween?.Kill();
    }
}
