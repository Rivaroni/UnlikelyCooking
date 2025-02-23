using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MotionDetection", menuName = "Cooking/Motion")]
public abstract class MotionDetection : ScriptableObject
{
    public float minPointDistance;
    public float pointRemovalTime;

    public abstract bool DetectMotion(List<Vector2> centeredPoints);
}
