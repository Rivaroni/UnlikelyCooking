using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MotionShape : ScriptableObject
{
    public float minPointDistance;
    public float pointRemovalTime;
    public Vector2 minShapeSize;
    public int maxPoints;

    public abstract bool DetectMotion(List<Vector2> centeredPoints);
}
