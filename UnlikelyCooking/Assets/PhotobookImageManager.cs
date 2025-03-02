using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class PhotobookImageManager : MonoBehaviour
{
    public CanvasGroup photoCanvas;
    public CanvasGroup flippedPhotoCanvas;
    private bool isFlipped;

    public void FlipPhoto()
    {
        OnFlipStart();
    }

    private void OnFlipStart() // probably should make the values a variable or get it from the interactable handler
    {
        isFlipped = !isFlipped;
        photoCanvas.interactable = false;
        photoCanvas.blocksRaycasts = false;
        flippedPhotoCanvas.interactable = false;
        flippedPhotoCanvas.blocksRaycasts = false;

        transform.DOKill();

        DG.Tweening.Sequence flipSequence = DOTween.Sequence();

        flipSequence.Append(transform.DOScaleX(1.1f, 0.15f)
            .SetEase(Ease.OutQuad));

        flipSequence.Append(transform.DOScaleX(1f, 0.15f).SetDelay(0.1f)
            .SetEase(Ease.OutQuad));

        //flipSequence.Insert(0, transform.DOScaleY(transform.localScale.y < 0 ? 1.1f : -1.1f, 0.15f).SetDelay(0.05f));
        //flipSequence.Insert(0.2f, transform.DOScaleY(transform.localScale.y < 0 ? 1f : -1f, 0.15f));

        flipSequence.Insert(0.1f, transform.DOScaleY(0, 0.1f).OnComplete(UpdateSprite));
        flipSequence.Insert(0.2f, transform.DOScaleY(1f, 0.1f));

        flipSequence.OnComplete(OnFlipComplete);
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
