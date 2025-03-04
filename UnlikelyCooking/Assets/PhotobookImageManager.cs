using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using UnityEngine.UI;

public class PhotobookImageManager : MonoBehaviour
{
    public CookbookManager cookbookManager;
    public GameHandler.GameScene memory;
    public CanvasGroup photoCanvas;
    public CanvasGroup bookCanvas;
    public Button bookButton;
    public CanvasGroup flippedPhotoCanvas;
    private bool isFlipped;
    private bool diveIntoMemory;
    private Camera cam;
    public bool isZooming = false;

    private void Start()
    {
        cam = Camera.main;
        isZooming = false;

        if(cookbookManager != null && cookbookManager.cameBackFromMemory)
        {
            FlipPhoto();
        }
    }

    public void FlipPhoto()
    {
        OnFlipStart(false);
    }

    public void SmudgeClicked()
    {
        OnFlipStart(true);
    }

    public void ResetMemoryRequirement()
    {
        RecipeHandler.Instance.ResetMemoryRequirement();
    }

    private void ZoomIntoPhoto()
    {
        isZooming = true;
        RecipeHandler.Instance.MemoryWatched = false;
        photoCanvas.interactable = false;
        photoCanvas.blocksRaycasts = false;
        bookCanvas.interactable = false;
        bookCanvas.blocksRaycasts = false;
        bookButton.interactable = false;
        flippedPhotoCanvas.interactable = false;
        flippedPhotoCanvas.blocksRaycasts = false;

        Sequence zoomSequence = DOTween.Sequence();

        zoomSequence.Append(cam.transform.DOMove(new Vector3(transform.position.x, transform.position.y, cam.transform.position.z), 2f));

        zoomSequence.Insert(0, cam.transform.DORotateQuaternion(transform.rotation, 2f));

        zoomSequence.Insert(0, cam.DOOrthoSize(0.5f, 3));

        zoomSequence.OnComplete(OnZoomComplete);
    }

    private void OnZoomComplete()
    {
        GameHandler.Instance.TransitionToMemory(memory);
    }

    private void OnFlipStart(bool zoomOnComplete)
    {
        isFlipped = !isFlipped;
        photoCanvas.interactable = false;
        photoCanvas.blocksRaycasts = false;
        flippedPhotoCanvas.interactable = false;
        flippedPhotoCanvas.blocksRaycasts = false;

        transform.DOKill();

        DG.Tweening.Sequence flipSequence = DOTween.Sequence();

        flipSequence.Append(transform.DOScaleY(1.1f, 0.15f)
            .SetEase(Ease.OutQuad));

        flipSequence.Append(transform.DOScaleY(1f, 0.15f).SetDelay(0.1f)
            .SetEase(Ease.OutQuad));

        //flipSequence.Insert(0, transform.DOScaleY(transform.localScale.y < 0 ? 1.1f : -1.1f, 0.15f).SetDelay(0.05f));
        //flipSequence.Insert(0.2f, transform.DOScaleY(transform.localScale.y < 0 ? 1f : -1f, 0.15f));

        flipSequence.Insert(0.1f, transform.DOScaleX(0, 0.1f).OnComplete(UpdateSprite));
        flipSequence.Insert(0.2f, transform.DOScaleX(1f, 0.1f));

        flipSequence.OnComplete(OnFlipComplete);
        if (zoomOnComplete)
            flipSequence.OnComplete(ZoomIntoPhoto);
    }

    private void UpdateSprite()
    {
        if(isFlipped)
        {
            photoCanvas.alpha = 0;
            flippedPhotoCanvas.alpha = 1;
        }else
        {
            flippedPhotoCanvas.alpha = 0;
            photoCanvas.alpha = 1;
        }
    }

    private void OnFlipComplete()
    {
        if(isFlipped)
        {
            flippedPhotoCanvas.blocksRaycasts = true;
            flippedPhotoCanvas.interactable = true;
        }else
        {
            photoCanvas.blocksRaycasts = true;
            photoCanvas.interactable = true;
        }
    }
}
