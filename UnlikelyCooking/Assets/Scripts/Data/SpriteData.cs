using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpriteData
{
    public InteractableType interactableType;

    public Sprite defaultSprite, defaultSpriteOutline;

    public bool canCook;
    public Sprite cookedSprite, cookedSpriteOutline;
    public Sprite burnedSprite, burnedSpriteOutline;

    public bool canFlip;
    public Sprite flippedRawSprite, flippedRawSpriteOutline;
    public Sprite flippedCookedSprite, flippedCookedSpriteOutline;
    public Sprite flippedBurnedSprite, flippedBurnedSpriteOutline;

    public bool canOpen;
    public Sprite cutSprite, cutSpriteOutline;
    public Sprite emptySprite;

    public bool isTool;
    public Sprite usingToolSprite;

    public bool isContainer;
    public List<CookingSpriteStages> stages = new List<CookingSpriteStages>();
}
