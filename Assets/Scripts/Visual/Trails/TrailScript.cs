using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class TrailScript : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;
    [SerializeField] private SpriteRenderer sprRenderPrefab;
    [SerializeField] private float timeBetweenSprites;
    [SerializeField] private float lifeTime = 1;
    private float timer;
    public List<SpriteRenderer> currentSprites;
    public List<float> spriteLifetime;

    [SerializeField] private bool randomRotation;
    public static TrailParent trailParent; //Use to keep hierarchy clean
    private void OnEnable()
    {
        if (trailParent == null)
        {
            trailParent = GameObject.FindGameObjectWithTag("TrailParent").GetComponent<TrailParent>();
        }
    }
    private void Update()
    {
        if(timer < timeBetweenSprites)
        {
            timer += Time.deltaTime;
        }
        else
        {
            timer = 0;
            SpriteRenderer newSprite = Instantiate(sprRenderPrefab);
            newSprite.transform.parent = trailParent.transform;
            newSprite.transform.position = this.transform.position;
            newSprite.sprite = sprites[Random.Range(0, sprites.Length)];

            float angle = 0;

            if (randomRotation) angle = Random.Range(0, 360);
            else angle = this.transform.eulerAngles.z;
            newSprite.transform.eulerAngles = new Vector3(0, 0, angle);

            currentSprites.Add(newSprite);
            spriteLifetime.Add(lifeTime);
        }

        for (int i = spriteLifetime.Count-1; i >= 0; i--)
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
    private void OnDestroy()
    {
        for(int i = 0; i < currentSprites.Count; i++)
        {
            trailParent.currentSprites.Add(currentSprites[i]);
            trailParent.spriteLifetime.Add(spriteLifetime[i]);
        }
    }
}
