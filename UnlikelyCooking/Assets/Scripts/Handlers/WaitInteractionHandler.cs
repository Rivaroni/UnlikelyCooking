using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

[System.Serializable]
public class WaitRecipeStep
{
    public float waitTime = 5f;
    public WaitInteractionHandler.WaitStateChange[] stateChangesOnComplete;

    public string waitingMessage = "";
    public AudioClip waitingSound;
}

public class WaitInteractionHandler : MonoBehaviour
{
    public static WaitInteractionHandler Instance { get; private set; }

    [Serializable]
    public class WaitStateChange
    {
        public InteractiveObjectType targetType;
        public Sprite spriteToChangeTo;
        public AudioClip soundEffect;
        public bool enableObject = false;
        public bool disableObject = false;
        public bool changeSpriteColor = false;
        public bool ignoreHover = false;
        public bool returnToOrigin = false;
        public bool moveToPoint = false;

        public Vector3 targetPosition;
        public float moveDuration = 1f;
        public Ease easeType = Ease.OutQuad;
        public bool moveBackOnceDone = false;
    }

    private RecipeHandler recipeHandler;
    private InteractiveObjectHandler objectHandler;
    private Coroutine currentWaitCoroutine;

    private GameObject waitTargetObject;
    private float remainingWaitTime;
    private WaitStateChange[] pendingStateChanges;
    private bool isWaitingActive = false;
    private float waitStartTime;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(InitializeAfterSceneLoad());
    }

    private IEnumerator InitializeAfterSceneLoad()
    {
        yield return null;

        recipeHandler = RecipeHandler.Instance;
        objectHandler = InteractiveObjectHandler.Instance;

        if (isWaitingActive && waitTargetObject != null)
        {
            float elapsedTime = Time.time - waitStartTime;
            float adjustedWaitTime = remainingWaitTime - elapsedTime;

            if (adjustedWaitTime > 0)
            {
                StartCoroutine(WaitCoroutine(waitTargetObject, adjustedWaitTime, pendingStateChanges));
            }
            else
            {
                ApplyStateChanges(pendingStateChanges);
                CompleteWait(waitTargetObject);
            }
        }
    }

    private void Start()
    {
        recipeHandler = RecipeHandler.Instance;
        objectHandler = InteractiveObjectHandler.Instance;
    }

    public void StartWaiting(GameObject targetObject, float waitTime, WaitStateChange[] stateChanges = null)
    {
        if (currentWaitCoroutine != null)
        {
            StopCoroutine(currentWaitCoroutine);
        }

        waitTargetObject = targetObject;
        remainingWaitTime = waitTime;
        pendingStateChanges = stateChanges;
        isWaitingActive = true;
        waitStartTime = Time.time;

        currentWaitCoroutine = StartCoroutine(WaitCoroutine(targetObject, waitTime, stateChanges));
        Debug.Log($"Started waiting for {waitTime} seconds on {targetObject?.name ?? "null"}");
    }

    private IEnumerator WaitCoroutine(GameObject targetObject, float waitTime, WaitStateChange[] stateChanges)
    {
        yield return new WaitForSeconds(waitTime);

        ApplyStateChanges(stateChanges);
        CompleteWait(targetObject);
    }

    private void ApplyStateChanges(WaitStateChange[] stateChanges)
    {
        if (stateChanges != null && objectHandler != null)
        {
            foreach (var change in stateChanges)
            {
                GameObject targetObj = objectHandler.GetObjectByType(change.targetType);

                if (targetObj != null)
                {
                    if (change.spriteToChangeTo != null && !change.moveBackOnceDone)
                    {
                        SpriteRenderer renderer = targetObj.GetComponent<SpriteRenderer>();
                        if (renderer != null)
                        {
                            renderer.sprite = change.spriteToChangeTo;
                        }
                    }

                    if (change.soundEffect != null)
                    {
                        AudioSource audioSource = targetObj.GetComponent<AudioSource>();
                        if (audioSource != null)
                        {
                            audioSource.clip = change.soundEffect;
                            audioSource.Play();
                        }
                        else
                        {
                            AudioSource.PlayClipAtPoint(change.soundEffect, targetObj.transform.position);
                        }
                    }

                    if (change.enableObject)
                    {
                        targetObj.SetActive(true);

                        Ingredient ingredient = targetObj.GetComponent<Ingredient>();
                        if (ingredient != null)
                        {
                            ingredient.EnableInteractions(true);

                            if (change.ignoreHover)
                            {
                                ingredient.ignoreHover = true;
                            }

                            if(change.returnToOrigin)
                            {
                                
                                ingredient.PlayReturnAnimation(2f);
                                ingredient.EnableInteractions(false);
                                ingredient.spriteRenderers.sortingOrder = 2;
                            }

                            if (change.changeSpriteColor)
                            {
                                ingredient.spriteRenderers.color = Color.yellow;
                            }
                            ingredient.spriteRenderers.enabled = true;
                        }
                    }

                     Ingredient ingredient1 = targetObj.GetComponent<Ingredient>();
                        if (ingredient1 != null)
                        {
                            if (change.ignoreHover)
                            {
                                ingredient1.ignoreHover = true;
                            }
                        }
                    if (change.moveToPoint)
                    {
                        DOTween.Kill(targetObj.transform);
                        
                        Vector3 originalPosition = targetObj.transform.position;
                        
                        targetObj.transform.DOMove(change.targetPosition, change.moveDuration)
                            .SetEase(change.easeType)
                            .OnComplete(() => {
                                Debug.Log($"Object {targetObj.name} moved to {change.targetPosition}");
                                
                            if (change.spriteToChangeTo != null)
                            {
                                SpriteRenderer renderer = targetObj.GetComponent<SpriteRenderer>();
                                if (renderer != null)
                                {
                                    renderer.sprite = change.spriteToChangeTo;
                                }
                            }

                                if (change.moveBackOnceDone)
                                {
                                    

                                    Debug.Log($"Moving {targetObj.name} back to original position: {originalPosition}");
                                    targetObj.transform.DOMove(originalPosition, change.moveDuration)
                                        .SetEase(change.easeType)
                                        .OnComplete(() => {
                                            Debug.Log($"Object {targetObj.name} returned to original position");
                                            
                                        });
                                }
                            });
}

                    if (change.disableObject)
                    {
                        targetObj.SetActive(false);
                    }
                }
                else
                {
                    Debug.LogWarning($"[WaitInteractionHandler] Could not find object of type {change.targetType}");
                }
            }
        }
    }

    private void CompleteWait(GameObject targetObject)
    {
        if (recipeHandler != null && targetObject != null)
        {
            recipeHandler.TryCompleteInteraction(targetObject, RecipeInteractionType.Wait);
        }

        ResetWaitState();
    }

    private void ResetWaitState()
    {
        isWaitingActive = false;
        currentWaitCoroutine = null;
        waitTargetObject = null;
        pendingStateChanges = null;
    }

    public void ForceCompleteWaiting()
    {
        if (isWaitingActive && waitTargetObject != null)
        {
            if (currentWaitCoroutine != null)
            {
                StopCoroutine(currentWaitCoroutine);
            }

            ApplyStateChanges(pendingStateChanges);
            CompleteWait(waitTargetObject);
        }
    }

    public void CancelWaiting()
    {
        if (currentWaitCoroutine != null)
        {
            StopCoroutine(currentWaitCoroutine);
        }

        ResetWaitState();
    }

    public float GetWaitProgress()
    {
        if (!isWaitingActive || remainingWaitTime <= 0)
            return 1f;

        float elapsedTime = Time.time - waitStartTime;
        return Mathf.Clamp01(elapsedTime / remainingWaitTime);
    }

    public bool IsWaiting()
    {
        return isWaitingActive;
    }
}