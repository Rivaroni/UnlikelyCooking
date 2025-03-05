using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HeatHandler : InteractableHandler
{
    public AudioSource fireSoundEffect;
    public AudioSource boilingWaterSource;
    public float angleStepping;
    public FireSpriteHandler fire;
    public ParticleSystem boilingPS;
    public float defaultROT;
    public Sprite normalSprite;
    public Sprite hoverAndInteractSprite;

    public AnimationCurve tempCurve;
    public float tempMultiplier;
    public Container container;

    private float boilingTime;
    private float temperature = 999f;
    private float startAngle = -90;
    private float angle;
    private bool isInteractedWith;
    private SpriteRenderer sprite;
    private bool isHovered;

    private Camera cam;
    private bool forceShutOff = false;

    public override InteractableType Type
    {
        get { return InteractableType.ApplianceGadget; }
    }

    // Just for testing purposes we can make it a radial knob so u can turn the heat to a certain temperature if we want to be complex
    protected override void Start()
    {
        base.Start();
        sprite = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        angle = 40;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }

    private void Update()
    {
        if(forceShutOff)
            return;
        if(isInteractedWith)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 5.23f;

            Vector3 objectPos = cam.WorldToScreenPoint(transform.position);
            mousePos.x = mousePos.x - objectPos.x;
            mousePos.y = mousePos.y - objectPos.y;

            if(mousePos.y < 0)
                mousePos.y = 0;

            angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg + startAngle;

            if (angle < -40)
                angle = -40;
            else if (angle > 40)
                angle = 40;
        }

        //transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 0, angle)), Time.deltaTime * 15);
        angle = GetClosestNumber(angle, angleStepping);
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
        SetTemp(Mathf.InverseLerp(40, -40, angle));
    }

    private void SetTemp(float angleStrength)
    {
        temperature = tempCurve.Evaluate(angleStrength);
        if(fireSoundEffect != null)
            fireSoundEffect.volume = temperature / 3;
        fire.UpdateFire(temperature);

        if(temperature > 0.1f)
        {
            boilingTime += Time.deltaTime;
        }else
        {
            boilingTime -= Time.deltaTime;
        }

        boilingTime = Mathf.Clamp(boilingTime, -1f, 6);

        if(boilingTime > 3)
        {

        }
        else
        {

        }

        var emission = boilingPS.emission;
        emission.rateOverTime = Mathf.Lerp(0, defaultROT, Mathf.InverseLerp(0, 6, boilingTime));
        boilingWaterSource.volume = Mathf.Lerp(0, 0.1f, Mathf.InverseLerp(0, 6, boilingTime));

        temperature *= tempMultiplier;
        container.SetTemperature(temperature);
    }

    public override bool CanInteract(ToolType currentTool)
    {
        return currentTool == ToolType.Hand;
    }

    public override void OnInteract(ToolType toolUsed)
    {
        if (interactionValidator != null)
        {
            interactionValidator.ValidateInteraction(gameObject, RecipeInteractionType.Hand); // pry can make this more modular and send the ToolType instead 
        }

        isInteractedWith = true;
        sprite.sprite = hoverAndInteractSprite;
    }

    public override void OnInteractionEnd(ToolType toolUsed)
    {
        isInteractedWith = false;
        if (!isHovered)
            sprite.sprite = normalSprite;
    }

    public override void OnHoverEnter()
    {
        isHovered = true;
        sprite.sprite = hoverAndInteractSprite;
    }

    public override void OnHoverExit()
    {
        isHovered = false;
        if (!isInteractedWith)
            sprite.sprite = normalSprite;
    }

    public override GameObject GetObject()
    {
        return this.gameObject;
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

public void ResetHeat()
{
    Debug.Log("Reset heat turning off stove");
    forceShutOff = true;
    angle = -40;
    
    transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    
    boilingTime = -1f;
    
    sprite.sprite = normalSprite;
    
    isInteractedWith = false;
    
    fire.ResetFire();
    
    if (boilingPS != null && boilingPS.isPlaying)
    {
        boilingPS.Stop(true);
        var emission = boilingPS.emission;
        emission.rateOverTime = 0;
    }
    if (container != null)
    {
        container.SetTemperature(0);
    }
}
}
