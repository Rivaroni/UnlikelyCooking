using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ComerIn : MonoBehaviour
{
    public Vector3 comeInFromPos;
    public float comeInDelay = 0.2f;
    public float comeInDuration = 0.35f;
    private Vector3 ogPosition;

    private void Start()
    {
        ogPosition = transform.position;
        transform.position = comeInFromPos;
    }

    private void OnEnable()
    {
        GameHandler.Instance.OnSpecialEvent += GetPulledIn; // Subscribe to event
    }

    private void OnDisable()
    {
        GameHandler.Instance.OnSpecialEvent -= GetPulledIn; // Unsubscribe when disabled
    }

    private void GetPulledIn(float extraDelay)
    {
        transform.DOMove(ogPosition, comeInDuration).SetDelay(comeInDelay + extraDelay).SetEase(Ease.OutQuad);
        transform.DOPunchRotation(Vector3.forward * Random.Range(-30f, 30f), 0.2f).SetDelay(comeInDelay + extraDelay + 0.1f); ;
        transform.DOPunchScale(Vector3.one * 0.025f, 0.15f).SetDelay(comeInDuration + comeInDelay + extraDelay);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(comeInFromPos, 0.5f);
        Gizmos.DrawLine(comeInFromPos, transform.position);
    }
}
