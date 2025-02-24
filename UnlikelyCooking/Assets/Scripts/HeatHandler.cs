using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HeatHandler : InteractableHandler
{
    public Container container;

    private float temperature = 999f;
    private float startAngle = -90;
    private bool isInteractedWith;

    public override InteractableType Type
    {
        get { return InteractableType.ApplianceGadget; }
    }

    // Just for testing purposes we can make it a radial knob so u can turn the heat to a certain temperature if we want to be complex
    void Start()
    {

    }

    private void Update()
    {
        if(isInteractedWith)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 5.23f;

            Vector3 objectPos = Camera.main.WorldToScreenPoint(transform.position);
            mousePos.x = mousePos.x - objectPos.x;
            mousePos.y = mousePos.y - objectPos.y;

            float angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg + startAngle;
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, 0, angle)), Time.deltaTime * 15);
        }
    }

    // Sets the temperature to temp value when clicking the knob
    void OnMouseDown()
    {
        if(container != null)
        {
            container.SetTemperature(temperature);
            Debug.Log("Temperature set to: " + temperature);
        }

    }

    public override bool CanInteract(ToolType currentTool)
    {
        return currentTool == ToolType.Hand;
    }

    public override void OnInteract(ToolType toolUsed)
    {
        isInteractedWith = true;
    }

    public override void OnInteractionEnd(ToolType toolUsed)
    {
        isInteractedWith = false;
    }

    public override GameObject GetObject()
    {
        return this.gameObject;
    }
}
