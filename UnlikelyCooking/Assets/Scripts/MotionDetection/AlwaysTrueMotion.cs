using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAlwaysTrue", menuName = "Cooking/Motion/AlwaysTrue")]
public class AlwaysTrueMotion : MotionShape
{
    public override bool DetectMotion(List<Vector2> centeredPoints)
    {
        return true;
    }
}

