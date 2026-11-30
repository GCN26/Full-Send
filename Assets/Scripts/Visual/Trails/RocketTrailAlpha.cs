using UnityEngine;

public class RocketTrailAlpha : MonoBehaviour
{
    float timer = 0;
    public SpriteRenderer render;
    public float speed = 1;

    void Update()
    {
        if (timer < 1)
        {
            timer += Time.deltaTime * speed;
        }
        else timer = 1;

        render.color = new Color(render.color.r,render.color.g,render.color.b,timer);
    }
}
