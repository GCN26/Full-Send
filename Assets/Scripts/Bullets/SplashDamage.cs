using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class SplashDamage : MonoBehaviour
{
    //Make two lists, one for turrets and one for enemies.
    //When a turret/enemy enters the trigger, it adds them to the list and deals damage ONCE.
    //If the turret/enemy is already in the list, it does not get readded.

    //This script is utilized for both rockets and ship deaths.
    public int damage;
    public List<TurretBaseClass> turretList;
    public List<EnemyBaseClass> enemyList;
    public bool trueIfHitsAlly;
    private bool hasHitPlayer = false;
    public float lifetime = .75f;
    private float lifetimeMax;
    private float alpha;
    SpriteRenderer spriteRenderer;
    public Sprite[] sprites;

    [SerializeField]
    private float scrollSpeed = 1;
    [SerializeField]
    private bool paused;
    private float position; 
    private void FixedUpdate()
    {
        //Pause if mission is paused
        if (!paused)
        {
            transform.position = new(transform.position.x - (Time.fixedDeltaTime * scrollSpeed), this.transform.position.y, 0);
        }
        

    }
    private void OnEnable()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        lifetimeMax = lifetime;
    }
    private void Update()
    {
        if(lifetime > 0)
        {
            lifetime -= Time.deltaTime;
            spriteRenderer.sprite = sprites[Mathf.Min(sprites.Length-1,Mathf.RoundToInt(sprites.Length * (lifetimeMax - lifetime)))];
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (trueIfHitsAlly)
        {
            if (collision.CompareTag("Turret"))
            {
                TurretBaseClass t = collision.GetComponent<TurretBaseClass>();
                if (!turretList.Contains(t))
                {
                    turretList.Add(t);
                    t.TakeDamage(damage);
                }
            }
            if (collision.CompareTag("Player") && !hasHitPlayer)
            {
                PlayerMovement p = collision.GetComponent<PlayerMovement>();
                hasHitPlayer = true;
            }
        }
        else
        {
            if (collision.CompareTag("Enemy"))
            {
                EnemyBaseClass e = collision.GetComponent<EnemyBaseClass>();
                if (!enemyList.Contains(e))
                {
                    enemyList.Add(e);
                    e.TakeDamage(damage);
                }
            }
        }
    }
}
