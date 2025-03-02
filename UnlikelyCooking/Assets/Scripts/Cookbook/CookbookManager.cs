using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CookbookManager : MonoBehaviour
{
    public bool overrideStartPos = false;
    public Vector3 startPos;
    public Vector3 startRot;

    public Vector3 endPos;
    public Vector3 endRot;

    public float tweenDuration;

    private bool isIn;

    [SerializeField] private PhotobookImageManager photobookImageManager;

    private void Start()
    {
        if(overrideStartPos)
        {
            startPos = transform.position;
        }else
        {
            transform.position = startPos;
        }

        photobookImageManager = FindObjectOfType<PhotobookImageManager>();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab) && !photobookImageManager.isZooming)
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
            transform.DOMove(endPos, tweenDuration);
            transform.DORotate(endRot, tweenDuration);
        }
        isIn = !isIn;

    }
}
