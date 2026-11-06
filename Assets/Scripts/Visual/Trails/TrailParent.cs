using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Trail parent handles both parenting of trail particles to keep the hierarchy clean and the management of particles that lose their original script such as those spawned from bullets.
/// A static instance of TrailParent is assigned to all TrailScripts when the first one is created. Only one should be in a scene at any given time.
/// </summary>
public class TrailParent : MonoBehaviour
{
    public List<SpriteRenderer> currentSprites;
    public List<float> spriteLifetime;

    private void Update()
    {
        for (int i = spriteLifetime.Count - 1; i >= 0; i--)
        {
            if (spriteLifetime[i] <= 0)
            {
                Destroy(currentSprites[i].gameObject);
                currentSprites.RemoveAt(i);
                spriteLifetime.RemoveAt(i);
                continue;
            }
            else
            {
                spriteLifetime[i] -= Time.deltaTime;
                Color currentColor = currentSprites[i].color;
                currentSprites[i].color = new Color(currentColor.r, currentColor.g, currentColor.b, spriteLifetime[i]);
            }
        }
    }
}
