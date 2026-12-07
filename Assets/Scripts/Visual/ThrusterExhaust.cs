using UnityEngine;

public class ThrusterExhaust : MonoBehaviour
{
    [SerializeField] private SpriteRenderer render;
    float flipTimer;
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private PlayerMovement player;

    [SerializeField] private int thrusterNum;
    [SerializeField] private Vector3 baseScale = new Vector3(1,1,1);
    [SerializeField] private float animSpeed = 1;

    public void Update()
    {
        flipTimer += Time.deltaTime * sprites.Length * animSpeed;
        if(flipTimer >= sprites.Length)
        {
            flipTimer = 0;
        }
        int index = (int)flipTimer;
        render.sprite = sprites[index];

        if(player.movementVector.x > 0)
        {
            render.transform.localScale = baseScale * 1.15f;
        }
        else if (player.movementVector.x < 0)
        {
            render.transform.localScale = baseScale * .65f;
        }
        else
        {
            render.transform.localScale = baseScale;
        }

        if (player.shipAnimator.sprites[0] == player.spriteNormal[0])
        {
            if (thrusterNum == 1)
            {
                transform.localPosition = new Vector3(-2, .5f, 0);
            }
            else if (thrusterNum == 2)
            {
                transform.localPosition = new Vector3(-2, -.5f, 0);
            }
        }
        else if (player.shipAnimator.sprites[0] == player.spriteUp[0])
        {
            if (thrusterNum == 1)
            {
                transform.localPosition = new Vector3(-2, .45f, 0);
            }
            else if (thrusterNum == 2)
            {
                transform.localPosition = new Vector3(-2, -.35f, 0);
            }
        }
        else if (player.shipAnimator.sprites[0] == player.spriteDown[0])
        {
            if (thrusterNum == 1)
            {
                transform.localPosition = new Vector3(-2, .35f, 0);
            }
            else if (thrusterNum == 2)
            {
                transform.localPosition = new Vector3(-2, -.45f, 0);
            }
        }

    }
}
