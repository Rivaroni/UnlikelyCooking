using System;
using System.Collections;
using UnityEngine;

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
    }

    private RecipeHandler recipeHandler;
    private InteractiveObjectHandler objectHandler;
    private Coroutine currentWaitCoroutine;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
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

        currentWaitCoroutine = StartCoroutine(WaitCoroutine(targetObject, waitTime, stateChanges));
        Debug.Log($"Started waiting for {waitTime} seconds on {targetObject.name}");
    }

    private IEnumerator WaitCoroutine(GameObject targetObject, float waitTime, WaitStateChange[] stateChanges)
    {
        yield return new WaitForSeconds(waitTime);
        
        if (stateChanges != null && objectHandler != null)
        {
            foreach (var change in stateChanges)
            {
                GameObject targetObj = objectHandler.GetObjectByType(change.targetType);
                
                if (targetObj != null)
                {
                    if (change.spriteToChangeTo != null)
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
                        }
                    }
                    
                    if (change.disableObject)
                    {
                        targetObj.SetActive(false);
                    }
                }
            }
        }

        if (recipeHandler != null)
        {
            recipeHandler.TryCompleteInteraction(targetObject, RecipeInteractionType.Wait);
        }
        
        currentWaitCoroutine = null;
    }
}