using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdvUIAnim : MonoBehaviour
{
    public Image image;
    public List<Sprite> sprites;
    public float speed = 1;
    private int currentIndex = 0;
    private float timer;
    public int loopStartIndex;
    void Start()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime * speed;
        if (timer >= 1)
        {
            currentIndex++;
            if (currentIndex == sprites.Count) currentIndex = loopStartIndex;

            image.sprite = sprites[currentIndex];

            timer = 0;
        }
    }
}
