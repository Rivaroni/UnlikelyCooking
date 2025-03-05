using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ComerInTamale : ComerIn
{
    public Sprite[] spritesFillingUp;
    public SpriteRenderer spriteRenderer;

    public override void GetPulledIn(float extraDelay)
    {
        transform.DOMove(ogPosition, comeInDuration).SetDelay(comeInDelay + extraDelay).SetEase(Ease.OutQuad);
        transform.DOPunchRotation(Vector3.forward * Random.Range(-30f, 30f), 0.2f).SetDelay(comeInDelay + extraDelay + 0.1f);
        transform.DOPunchScale(Vector3.one * 0.025f, 0.15f).SetDelay(comeInDuration + comeInDelay + extraDelay);

        pullInEvent?.Invoke();
    }

    public override void GetPulledOut()
    {
        StartCoroutine(PullOut());
    }

    IEnumerator PullOut()
    {
        for (int i = 0; i < spritesFillingUp.Length; i++)
        {
            spriteRenderer.sprite = spritesFillingUp[i];
            yield return new WaitForSeconds(Random.Range(0.8f, 1.25f));
        }

        if (pullOutPos.magnitude > 0.1f)
        {
            if (pickupAnimation)
            {
                transform.DOScale(1.05f, pullOutDelay).SetDelay(0.5f);
                transform.DOScale(1, pullOutDelay).SetDelay(pullOutDuration + pullOutDelay + 0.5f + 0.5f);
            }
            transform.DOMove(pullOutPos, pullOutDuration).SetDelay(pullOutDelay + 0.25f + 0.5f);
            //transform.DOPunchScale(Vector3.one * 0.025f, 0.15f).SetDelay(pullOutDuration + pullOutDelay);
        }

        transform.DORotate(Vector3.forward * pullOutRot, pullOutDuration).SetDelay(pullOutDelay + 0.1f + 0.5f);

        pullOutEvent?.Invoke();
    }
}
