using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HeatHandler : MonoBehaviour
{
    private Container container;

    private float temperature = 999f;

    // Just for testing purposes we can make it a radial knob so u can turn the heat to a certain temperature if we want to be complex
    void Start()
    {
        container = FindObjectOfType<Container>();
        if (container == null)
        {
            Debug.LogError("Container component not found on the object.");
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

}
