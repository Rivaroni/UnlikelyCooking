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
            bars[i].transform.DOLocalMove(bars[i].transform.localPosition + expandDirs[i] *amount, 1f);
        }
    }
}
