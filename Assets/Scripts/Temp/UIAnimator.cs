using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAnimator : MonoBehaviour
{
    public Image image;
    public List<Sprite> sprites;
    public float speed = 1;
    private int currentIndex = 0;
    private float timer;
    void Start()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime * speed;
        if(timer >= 1)
        {
            currentIndex++;
            if (currentIndex == sprites.Count) currentIndex = 0;

            image.sprite = sprites[currentIndex];

            timer = 0;
        }
    }
}
