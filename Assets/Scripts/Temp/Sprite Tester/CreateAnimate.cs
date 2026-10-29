using System.Collections.Generic;
using UnityEngine;

public class CreateAnimate : MonoBehaviour
{
    public List<Sprite> spriteList;
    public int animSpeedFPS;
    float timer;
    public int loopcoutner;

    public SpriteRenderer spriteRenderer;
    private void FixedUpdate()
    {
        if (spriteList.Count > 0)
        {
            //Dude this software's sprite animation tools suck ASS they make me wanna merge without looking

            //Get preferred FPS
            float switchFrameAfter = 1 / (float)animSpeedFPS;
            timer += Time.fixedDeltaTime;
            //Once target is reached, switch frame to next in list. If end of list is reached, loop back to index 0.
            if (timer >= switchFrameAfter)
            {
                timer = 0;
                loopcoutner++;
                if (loopcoutner > spriteList.Count - 1)
                {
                    loopcoutner = 0;
                }
                spriteRenderer.sprite = spriteList[loopcoutner];
                spriteRenderer.sprite.texture.filterMode = FilterMode.Point;
            }
        }
        else
        {
            timer = 0;
        }
    }
}
