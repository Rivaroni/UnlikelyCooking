using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class RecipeStep
{
    [TextArea(2, 5)]
    public string instruction;
    public List<StepInteraction> validInteractions = new List<StepInteraction>();
    public bool enforceOrder = false;
    
    public bool isWaitingStep = false;
    public WaitRecipeStep waitStepData;
    
    [HideInInspector]
    public bool isCompleted = false;
    public bool isHidden = false;
}

[System.Serializable]
public class StepInteraction
{
    [SerializeField] private InteractiveObjectType targetObjectType;
    [SerializeField] private RecipeInteractionType interactionType;
    
    [HideInInspector]
    public bool isCompleted = false;

    public GameObject TargetObject => 
        InteractiveObjectHandler.Instance?.GetObjectByType(targetObjectType);
    
    public InteractiveObjectType TargetObjectType => targetObjectType;
    public RecipeInteractionType InteractionType => interactionType;
}

public enum InteractiveObjectType
{
    None,
    RamenPacket,
    VeggiePacket,
    SeasoningPacket,
    Noodles,
    Pot,
    StoveKnob,
    Butter,
    Garlic,
    Meat,
    CoolMeat,
    CornHusk,
    MasaFlour,
    ChickenBroth,
    MasaDough,
    Chicken,
    Tamale,
    MixingBowl,
    Lemon,
    Cup,
    CupLid,
    Alc,
    MeasuringCup,
    SoySauce,
    Honey,
    Egg,
    Veggies,
    FancyGlass,
    FancyLemon,
    CuttingBoard,
    FancyBowl,
    Knife,
    CutEgg,
    CutOnion,
    // Add all potential objects here
}

public enum RecipeInteractionType
{
    Hand,
    Scissors,
    Knife,
    Tongs,
    PlaceInContainer,
    PlaceInBowl,
    RemoveFromContainer,
    RemoveFromBowl,
    SetTemperature,
    Wait,
    Stir,
    Season,
    Serve,
    Cooked,
    Burned,
    Flipped,
    FreePlacement,
    Spread,
    MustOpen,
    Fold,
    DoneMixing,
    DoneSpreading,
    WatchMemory,
    MeasuringCupFilledLem,
    MeasuringCupFilledAlc,
    EnableCollider,
    DisableCollider,
    TurnOffHeat,
    ChangeSprite,
}