using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpriteData
{
    public Sprite rawSprite;

    public bool canCook;
    public Sprite cookedSprite;
    public Sprite burnedSprite;

    public bool canFlip;
    public Sprite flippedRawSprite;
    public Sprite flippedCookedSprite;
    public Sprite flippedBurnedSprite;

    public bool canOpen;
    public Sprite cutSprite;

    public bool isTool;



}
