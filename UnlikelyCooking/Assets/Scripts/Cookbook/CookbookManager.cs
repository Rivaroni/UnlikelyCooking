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
    public bool cameBackFromMemory;

    public float tweenDuration;
    public bool cantReturn;

    private bool isIn;

    [SerializeField] private PhotobookImageManager photobookImageManager;

    private void Awake()
    {
        //Check if coming back from memory
    }

    private void Start()
    {
        if(overrideStartPos)
        {
            startPos = transform.position;
            startRot = transform.rotation.eulerAngles;
        }else
        {
            if(!cameBackFromMemory)
            {
                transform.position = startPos;
                transform.rotation = Quaternion.Euler(startRot);
            }else
            {
                transform.position = endPos;
                transform.rotation = Quaternion.Euler(endRot);
            }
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
        if (isIn && cantReturn)
            return;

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

        if(cantReturn)
        {
            FindObjectOfType<PlayerHandler>().canInteractWithStuff = false;
            GetComponent<Canvas>().sortingOrder = 1000;
            GetComponentInChildren<Book>().GetComponent<CanvasGroup>().blocksRaycasts = true;
        }
    }
}
