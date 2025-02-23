using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionValuesGizmos : MonoBehaviour
{
    public bool doCircle;
    public float radius;

    public bool doLine;
    public float lineLength;

    public bool doSquare;
    public Vector2 squareSize;

    private void OnDrawGizmos()
    {
        if (doCircle)
            Gizmos.DrawWireSphere(transform.position, radius);

        if (doLine)
            Gizmos.DrawLine(transform.position, transform.position + Vector3.right * lineLength);

        if (doSquare)
            Gizmos.DrawWireCube(transform.position, squareSize);
    }
}
