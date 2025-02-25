using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IngredientData", menuName = "Cooking/Ingredient")]
public class IngredientData : ScriptableObject
{
    public string ingredientName;
    public SpriteData sprites;
    public float cookTime = 5f;
    public float burnThreshold = 10f;
    public float minCookTemperature = 100f;
    public bool requiresFlipping = false;
    public List<ToolType> validTools;
    public AudioClip pickupSound;
    public AudioClip dropSound;
}
