using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HeatHandler : InteractableHandler
{
    public FireSpriteHandler fire;
    public Sprite normalSprite;
    public Sprite hoverAndInteractSprite;

    public AnimationCurve tempCurve;
    public float tempMultiplier;
    public Container container;

    private float temperature = 999f;
    private float startAngle = -90;
    private float angle;
    private bool isInteractedWith;
    private SpriteRenderer sprite;
    private bool isHovered;

    private Camera cam;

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

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 0, angle)), Time.deltaTime * 15);
        SetTemp(Mathf.InverseLerp(40, -40, angle));
    }

    private void SetTemp(float angleStrength)
    {
        temperature = tempCurve.Evaluate(angleStrength);
        fire.UpdateFire(temperature);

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
}
