using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using DG.Tweening; // Import DOTween

public class MenuKnob : MonoBehaviour, IPointerClickHandler
{
    public enum KnobFunction
    {
        StartGame,
        ShowCredits
    }
    
    [Header("Main Settings")]
    public KnobFunction knobFunction = KnobFunction.StartGame;
    public GameObject creditsPanel;
    public FadeOverlay fadeOverlay;
    public float fadeTime = 1.5f;
    
    [Header("Knob Settings")]
    public Image knobImage;
    public float rotationDuration = 0.5f; // Duration for DOTween rotation
    public float activationAngle = 90f;
    public Ease rotationEase = Ease.OutBack; // Default ease type for rotation
    
    [Header("Credits Background")]
    public Image creditsBgImage; // Reference to the background image
    public float bgFadeInDuration = 0.4f; // Duration for background fade in
    public float bgFadeOutDuration = 0.3f; // Duration for background fade out
    public Ease bgFadeEase = Ease.OutQuad; // Ease type for background fade
    
    private float currentAngle = 0f;
    private bool isRotating = false;
    private bool hasTriggeredFunction = false;
    private Tween currentTween;
    private Tween bgFadeTween;
    private Color bgOriginalColor;

    private void Start()
    {
        if (knobImage == null)
            knobImage = GetComponent<Image>();
            
        if (fadeOverlay == null)
            fadeOverlay = FindObjectOfType<FadeOverlay>();
            
        // Store original background color and set alpha to 0
        if (creditsBgImage != null)
        {
            bgOriginalColor = creditsBgImage.color;
            // Start with fully transparent background
            Color startColor = bgOriginalColor;
            startColor.a = 0f;
            creditsBgImage.color = startColor;
            creditsBgImage.gameObject.SetActive(false);
        }
    }
    
    private void TriggerFunction()
    {
        switch (knobFunction)
        {
            case KnobFunction.StartGame:
                if (fadeOverlay != null)
                {
                    StartCoroutine(StartGameWithFade());
                }
                else
                {
                    Invoke("LoadSceneASD", 3);
                    fadeOverlay.FadeIn(3);
                }
                break;
                
            case KnobFunction.ShowCredits:
                if (creditsPanel != null)
                {
                    ShowCreditsWithBackground();
                }
                break;
        }
    }

    private void LoadSceneASD()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    private void ShowCreditsWithBackground()
    {
        // First fade in the background
        if (creditsBgImage != null)
        {
            // Kill any existing tween
            if (bgFadeTween != null && bgFadeTween.IsActive())
                bgFadeTween.Kill();
                
            creditsBgImage.gameObject.SetActive(true);
            
            // Start with transparent color
            Color startColor = bgOriginalColor;
            startColor.a = 0f;
            creditsBgImage.color = startColor;
            
            // Fade in the background
            bgFadeTween = creditsBgImage.DOFade(bgOriginalColor.a, bgFadeInDuration)
                .SetEase(bgFadeEase);
        }
        
        // Then show and animate the credits panel
        creditsPanel.SetActive(true);
        creditsPanel.transform.localScale = Vector3.zero;
        creditsPanel.transform.DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBack)
            .SetDelay(creditsBgImage != null ? 0.1f : 0f); // Slight delay after bg starts fading
    }
    
    private IEnumerator StartGameWithFade()
    {
        yield return StartCoroutine(fadeOverlay.FadeIn(fadeTime));
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        RotateKnob();
    }
    
    public void RotateKnob()
    {
        if (isRotating)
            return;
        
        isRotating = true;
        hasTriggeredFunction = false;
        
        // Kill any existing tween
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();
        
        float targetRotation = Mathf.Approximately(currentAngle, 0f) ? -activationAngle : 0f;
        
        // Create DOTween animation
        currentTween = DOTween.To(() => currentAngle, x => {
            currentAngle = x;
            knobImage.rectTransform.rotation = Quaternion.Euler(0, 0, x);
            
            // Check for activation threshold during animation
            if (!hasTriggeredFunction && targetRotation < 0 && x <= -activationAngle * 0.75f)
            {
                TriggerFunction();
                hasTriggeredFunction = true;
            }
        }, targetRotation, rotationDuration)
        .SetEase(rotationEase)
        .OnComplete(() => {
            isRotating = false;
        });
    }
    
    public void ResetKnob()
    {
        // Kill any existing tween
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();
        
        // Animate the knob back to original position
        currentTween = DOTween.To(() => currentAngle, x => {
            currentAngle = x;
            knobImage.rectTransform.rotation = Quaternion.Euler(0, 0, x);
        }, 0f, rotationDuration * 0.5f)
        .SetEase(Ease.InOutQuad)
        .OnComplete(() => {
            hasTriggeredFunction = false;
            isRotating = false;
        });
    }
    
    public void HideCredits()
    {
        if (creditsPanel != null)
        {
            // First animate credits panel disappearing
            creditsPanel.transform.DOScale(Vector3.zero, 0.3f)
                .SetEase(Ease.InBack)
                .OnComplete(() => {
                    creditsPanel.SetActive(false);
                    
                    // After credits panel is hidden, complete the reset sequence
                    if (creditsBgImage == null)
                    {
                        ResetKnob();
                    }
                });
                
            // Then fade out the background if it exists
            if (creditsBgImage != null)
            {
                // Kill any existing tween
                if (bgFadeTween != null && bgFadeTween.IsActive())
                    bgFadeTween.Kill();
                    
                // Fade out the background with slight delay
                bgFadeTween = creditsBgImage.DOFade(0f, bgFadeOutDuration)
                    .SetEase(bgFadeEase)
                    .SetDelay(0.1f) // Slight delay after credits start scaling down
                    .OnComplete(() => {
                        creditsBgImage.gameObject.SetActive(false);
                        ResetKnob();
                    });
            }
        }
        else
        {
            ResetKnob();
        }
    }
    
    private void OnDestroy()
    {
        // Clean up any active tweens when the object is destroyed
        if (currentTween != null && currentTween.IsActive())
            currentTween.Kill();
            
        if (bgFadeTween != null && bgFadeTween.IsActive())
            bgFadeTween.Kill();
    }
}