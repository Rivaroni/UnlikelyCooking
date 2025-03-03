using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class BlackbarManager : MonoBehaviour
{
    public Transform[] bars;
    public Vector3[] expandDirs;

    public void ExpandBars(float amount)
    {
        for (int i = 0; i < bars.Length; i++)
        {
            bars[i].transform.DOMove(bars[i].transform.position + expandDirs[i] *amount, 1f);
        }
    }
}
