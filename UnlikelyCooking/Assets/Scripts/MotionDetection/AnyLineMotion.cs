using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAnyLineMotion", menuName = "Cooking/Motion/AnyLineMotion")]
public class AnyLineMotion : MotionShape
{
    public float requiredSimilarity; // 1 being exact and -1 being opposite
    public float minLineDistance;
    public int maxMisses;

    public override bool DetectMotion(List<Vector2> centeredPoints)
    {
        if (Vector2.Distance(centeredPoints[0], centeredPoints[centeredPoints.Count - 1]) < minLineDistance)
            return false;

        Vector2 averageVector = Vector2.zero;
        for (int i = 1; i < centeredPoints.Count; i++)
        {
            averageVector += (centeredPoints[i] - centeredPoints[i - 1]).normalized;
        }

        averageVector.Normalize();

        int currentMisses = 0;
        for (int i = 1; i < centeredPoints.Count; i++)
        {
            Vector2 newVector = (centeredPoints[i] - centeredPoints[i - 1]).normalized;
            if (Vector2.Dot(newVector, averageVector) < 0.5f)
            {
                currentMisses++;
                if(currentMisses >= maxMisses)
                    return false;
            }
        }

        return true;
    }
}

