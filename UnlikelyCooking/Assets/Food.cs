using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour
{
    public float waitForTime;
    public FoodSceneManager foodSceneManager;
    public Sprite[] sprites;
    public float[] foodBiteSizes;
    private int currentBite;

    private SpriteRenderer spriteR;
    private bool finished;
    private float waitFor;

    private void Start()
    {
        spriteR = GetComponent<SpriteRenderer>();
        UpdateFood();
    }

    private void OnMouseDown()
    {
        UpdateFood();
    }

    private void Update()
    {
        waitFor -= Time.deltaTime;
    }

    private void UpdateFood()
    {
        if (finished || waitFor > 0)
            return;
        waitFor = waitForTime;
        spriteR.sprite = sprites[currentBite];
        foodSceneManager.TookBite(foodBiteSizes[currentBite]);
        currentBite++;
        if (currentBite >= sprites.Length)
        {
            finished = true;
            foodSceneManager.Finished();
        }
    }
}
