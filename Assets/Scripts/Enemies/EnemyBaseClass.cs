using System;
using System.Collections;
using System.Security.Cryptography;
using Unity.Behavior;
using Unity.Burst.Intrinsics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyBaseClass : MonoBehaviour
{
    [SerializeField]
    [Range (0,100)]
    private int health;
    public Rigidbody2D rb;

    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    private Transform shootPoint;
    [SerializeField]
    private int bulletDamage;
    [SerializeField]
    private float bulletSpeed;
    public Vector3 direction;

    private BehaviorGraphAgent agent;
    public Vector3 spawnPos, spawnOffset;

    [SerializeField]
    private int scrapDrop;

    [SerializeField]
    private Transform pointTrans, movePointTrans;
    public Vector3 pointPos, movePointPos;
    public GameObject pivot, shipSprite;

    private Coroutine rotateCo1, rotateCo2;

    private void OnEnable()
    {
        agent = GetComponent<BehaviorGraphAgent>();
        agent.BlackboardReference.SetVariableValue("SpawnMovePos", spawnPos);
        transform.position = spawnPos + spawnOffset;
    }
    private void Update()
    {
        pointTransform(pointTrans, pointPos);
        pointTransform(movePointTrans, movePointPos);
        rotateObjectToFaceTransform(pointTrans, pivot);
        rotateObjectToFaceTransform(movePointTrans, shipSprite);

        if (health <= 0)
        {
            enemyDeath();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            health -= bullet.damage;

            Destroy(bullet.gameObject);
        }
        else if (collision.CompareTag("Hazard"))
        {
            DebrisScript bullet = collision.GetComponent<DebrisScript>();

            enemyDeath();
        }
    }
    //Function will execute when enemy's health is below or at zero.
    private void enemyDeath()
    {
        GlobalBlackboard.blackboard.kills++;
        GlobalBlackboard.blackboard.enemies.Remove(this);
        GlobalBlackboard.blackboard.spendScrap(-scrapDrop);
        Destroy(gameObject);
        return;
    }

    public void OnFire()
    {
        GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
        GlobalBlackboard.blackboard.checkForBullets();

        BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
        shotBullet.shootBullet(BulletScript.bulletTeam.Enemy, bulletDamage, direction, bulletSpeed);
    }

    public void pointTransform(Transform obj, Vector3 pos)
    {
        var heading = pos - transform.position;
        Vector3 pointDirection = Vector3.zero;
        pointDirection = heading / heading.magnitude;

        float angle = 0;
        if(heading.x != 0) angle = Vector3.Angle(pointDirection, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        else if (heading.y != 0) angle = Vector3.Angle(pointDirection, Vector3.up) * -(heading.y / Mathf.Abs(heading.y));
        else angle = Vector3.Angle(pointDirection, Vector3.right);
        obj.localEulerAngles = new(0, 0, angle);
    }
    public void rotateObjectToFaceTransform(Transform tr,GameObject go)
    {
        go.transform.localEulerAngles = tr.localEulerAngles;
    }
}
