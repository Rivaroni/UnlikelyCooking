using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CookbookManager : MonoBehaviour
{
    public Vector3 startPos;
    public bool overrideStartPos = false;
    public Vector3 startRot;

    public float tweenDuration;

    private bool isIn;

    private void Start()
    {
        if(overrideStartPos)
        {
            startPos = transform.position;
        }else
        {
            transform.position = startPos;
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInOut();
        }
    }

    public void ToggleInOut()
    {
        transform.DOKill();
        if(isIn)
        {
            transform.DOMove(startPos, tweenDuration);
            transform.DORotate(startRot, tweenDuration);
        }else
        {
            transform.DOMove(Vector3.zero, tweenDuration);
            transform.DORotate(Vector3.zero, tweenDuration);
        }
        isIn = !isIn;

    }
}
