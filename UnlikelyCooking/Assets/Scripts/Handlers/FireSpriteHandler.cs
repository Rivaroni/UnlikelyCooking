using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class FireSpriteHandler : MonoBehaviour
{
    public AudioSource fireSound;
    public AnimationCurve customEase;
    public bool selfUpdate;

    public Vector2 scaleLerpBetween;
    public float framesPerSecond;
    public Sprite[] fireSprites;
    public SpriteRenderer sprite;

    private float timeTillNextFrame;
    private int currentFrame;
    private bool fireEnabled;

    private void Awake()
    {
        transform.localScale = Vector3.zero;
    }

    private void Update()
    {
        if(selfUpdate)
        {
            UpdateFire(1);
        }
    }

    public void UpdateFire(float value)
    {
        if(fireEnabled && value < 0.05f)
        {
            fireEnabled = false;
            if (fireSound != null && fireSound.isPlaying)
                fireSound.Stop();
            transform.DOScale(0, 0.15f).SetEase(customEase);
        }else if(!fireEnabled && value > 0.05f)
        {
            transform.DOKill();
            fireEnabled = true;
            if(fireSound != null)
                fireSound.Play();
        }

        if(fireEnabled)
        {
            float steppedValue = GetClosestNumber(value, 0.5f);
            transform.localScale = Vector3.one + Vector3.up * Mathf.Lerp(scaleLerpBetween.x, scaleLerpBetween.y, steppedValue);
        }

        timeTillNextFrame -= Time.deltaTime;
        if(timeTillNextFrame <= 0)
        {
            timeTillNextFrame = 1 / (framesPerSecond + value * 1);

            currentFrame++;
            if (currentFrame >= fireSprites.Length)
                currentFrame = 0;

            sprite.sprite = fireSprites[currentFrame];

        }
    }

public void ResetFire()
{
    transform.DOKill();
    
    fireEnabled = false;
    
    transform.DOScale(0, 0.15f).SetEase(customEase);
    
    currentFrame = 0;
    
    if (fireSprites != null && fireSprites.Length > 0 && sprite != null)
    {
        sprite.sprite = fireSprites[0];
    }
    
    timeTillNextFrame = 1 / framesPerSecond;
}

    static float GetClosestNumber(float value, float step)
    {
        // Get the absolute values of our arguments
        var absValue = Mathf.Abs(value);
        step = Mathf.Abs(step);

        // Determing the numbers on either side of value
        var low = absValue - absValue % step;
        var high = low + step;

        // Return the closest one, multiplied by -1 if value < 0
        var result = absValue - low < high - absValue ? low : high;
        return result * Mathf.Sign(value);
    }
}
