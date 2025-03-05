using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ComerIn : MonoBehaviour
{
    public bool finalOne;
    [Header("Pulling In")]
    public bool pullIn = true;
    public Vector3 comeInFromPos;
    public float comeInDelay = 0.2f;
    public float comeInDuration = 0.35f;

    [Header("Pulling Out")]
    public bool pullOut = false;
    public bool pickupAnimation;
    public Vector3 pullOutPos;
    public float pullOutRot;
    public float pullOutDelay = 0.2f;
    public float pullOutDuration = 0.35f;

    public UnityEngine.Events.UnityEvent pullInEvent;
    public UnityEngine.Events.UnityEvent pullOutEvent;

    protected Vector3 ogPosition;

    private void Start()
    {
        ogPosition = transform.position;

        if (pullIn)
            transform.position = comeInFromPos;
    }

    private void OnEnable()
    {
        if (pullIn)
            GameHandler.Instance.OnSpecialEvent += GetPulledIn;
        if (pullOut)
            GameHandler.Instance.OnCompletionEvent += GetPulledOut;
    }

    private void OnDisable()
    {
        if (pullIn)
            GameHandler.Instance.OnSpecialEvent -= GetPulledIn;
        if (pullOut)
            GameHandler.Instance.OnCompletionEvent -= GetPulledOut;
    }

    public virtual void GetPulledIn(float extraDelay)
    {
        transform.DOMove(ogPosition, comeInDuration).SetDelay(comeInDelay + extraDelay).SetEase(Ease.OutQuad);
        transform.DOPunchRotation(Vector3.forward * Random.Range(-30f, 30f), 0.2f).SetDelay(comeInDelay + extraDelay + 0.1f);
        transform.DOPunchScale(Vector3.one * 0.025f, 0.15f).SetDelay(comeInDuration + comeInDelay + extraDelay);

        pullInEvent?.Invoke();
    }

    public virtual void GetPulledOut()
    {

        if(pullOutPos.magnitude > 0.1f)
        {
            if(pickupAnimation)
            {
                transform.DOScale(1.05f, pullOutDelay).SetDelay(0.5f);
                transform.DOScale(1, pullOutDelay).SetDelay(pullOutDuration + pullOutDelay + 0.5f + 0.5f);
            }
            transform.DOMove(pullOutPos, pullOutDuration).SetDelay(pullOutDelay + 0.25f + 0.5f);
            //transform.DOPunchScale(Vector3.one * 0.025f, 0.15f).SetDelay(pullOutDuration + pullOutDelay);
        }

        transform.DORotate(Vector3.forward * pullOutRot, pullOutDuration).SetDelay(pullOutDelay + 0.1f + 0.5f);

        pullOutEvent?.Invoke();

        if(finalOne)
        {
            Camera.main.DOOrthoSize(30.4f, 10).SetDelay(5);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if(pullIn)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(comeInFromPos, 0.5f);
            Gizmos.DrawLine(comeInFromPos, transform.position);
        }

        if(pullOut)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(pullOutPos, 0.5f);
            Gizmos.DrawLine(transform.position, pullOutPos);
        }
    }
}
