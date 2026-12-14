using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SmokeAnimation : MonoBehaviour
{
    [SerializeField] List<Sprite> frames;
    [SerializeField] float frameRate = 12f; // frames per second
    [SerializeField] bool loop = true;

    Image image;               // UI
    SpriteRenderer spriteRenderer; // world

    float timer;
    int currentFrame;

    private void Awake()
    {
        image = GetComponent<Image>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        timer = 0f;
        currentFrame = 0;
        SetFrame(0);
    }

    private void Update()
    {
        if (frames == null || frames.Count == 0 || frameRate <= 0f)
            return;

        // change between the frames at frameRate
        timer += Time.deltaTime;
        float frameTime = 1f / frameRate;

        while (timer >= frameTime)
        {
            timer -= frameTime;
            currentFrame++;

            if (currentFrame >= frames.Count)
            {
                if (loop)
                    currentFrame = 0;
                else
                {
                    currentFrame = frames.Count - 1;
                    enabled = false;
                    return;
                }
            }

            SetFrame(currentFrame);
        }
    }

    void SetFrame(int index)
    {
        if (frames == null || index < 0 || index >= frames.Count)
            return;

        if (image) image.sprite = frames[index];
        if (spriteRenderer) spriteRenderer.sprite = frames[index];
    }
}