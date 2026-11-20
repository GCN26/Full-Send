using UnityEngine;

public class ShieldDamageArea : MonoBehaviour
{
    [SerializeField] private Collider2D col;
    public bool active;
    private float activeTimer;

    [SerializeField] private float spriteAnimSpeed = 1;
    public SpriteRenderer sprRend;
    public Sprite[] sprites;
    public int currentIndex;

    private float animTimer;
    private void Update()
    {
        currentIndex = Mathf.Max(0,currentIndex);
        if(activeTimer > 0 && active)
        {
            sprRend.sprite = sprites[4 + flickerAnim()];
            activeTimer -= Time.deltaTime;
        }
        else
        {
            if (active)
            {
                //Reset
                sprRend.sprite = sprites[0];

                counter = 0;
                currentIndex = 0;
                animTimer = 0;
                sprRend.enabled = false;
            }
            active = false;
            activeTimer = 0;
        }
        col.enabled = active;
    }
    public void chargeFunc(int stage)
    {
        if (!active)
        {
            if (stage < 4 && stage > 0)
            {
                sprRend.enabled = true;
                animTimer = 0;
                currentIndex = stage;
                sprRend.sprite = sprites[currentIndex];
            }
            else if (stage >= 4)
            {
                currentIndex = stage;
                activeTimer = 1;
                active = true;
            }
        }
    }

    public int flickerAnim()
    {
        animTimer += Time.deltaTime*spriteAnimSpeed;
        if (animTimer >= 2) animTimer = 0;
        return Mathf.FloorToInt(animTimer);
    }

    private int counter;
    public void testCharge()
    {
        counter++;
        chargeFunc(counter);
    }
}
