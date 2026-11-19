using UnityEngine;

public class AdvancedSpriteAnimLoop : MonoBehaviour
{
    public SpriteRenderer sprRend;
    public Sprite[] sprites;
    private int currentIndex;
    private float timer;
    public float speed = 1;
    public int loopStartIndex = 1;
    public bool killOnLoopEnd;

    private void Update()
    {
        timer += Time.deltaTime * speed;
        currentIndex = Mathf.FloorToInt(timer);
        if (currentIndex >= sprites.Length)
        {
            if (killOnLoopEnd) Destroy(gameObject);
            timer = loopStartIndex;
        }
        currentIndex = Mathf.FloorToInt(timer);
        sprRend.sprite = sprites[currentIndex];
    }
}
