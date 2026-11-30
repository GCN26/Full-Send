using UnityEngine;

public class BasicAnimLoop : MonoBehaviour
{
    public SpriteRenderer sprRend;
    public Sprite[] sprites;
    private int currentIndex;
    private float timer;
    public float speed = 1;

    private void Update()
    {
        timer += Time.deltaTime * speed;
        currentIndex = Mathf.FloorToInt(timer);
        if(currentIndex >= sprites.Length)
        {
            timer = 0;
        }
        currentIndex = Mathf.FloorToInt(timer);
        sprRend.sprite = sprites[currentIndex];
    }
}
