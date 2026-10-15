using UnityEngine;

public class ThrusterExhaust : MonoBehaviour
{
    public SpriteRenderer renderer;
    float flipTimer;
    public void Update()
    {
        flipTimer += Time.deltaTime;
        if(flipTimer > 0.25f)
        {
            flipTimer = 0;
            renderer.flipX = !renderer.flipX;
        }
    }
}
