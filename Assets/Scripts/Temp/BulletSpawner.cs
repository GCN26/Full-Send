using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject shootPoint;
    public Vector3 direction;
    public MissionManager missionManager;

    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    [Range(0f, 25f)]
    private float bulletSpeed;
    [SerializeField]
    [Range(0f, 10f)]
    private int bulletDamage;

    private readonly float bulletTimeGoal = 2f;
    private float bulletTimer = 0f;

    void Update()
    {
        bulletTimer += Time.deltaTime;
        if(bulletTimer >= bulletTimeGoal)
        {
            bulletTimer = 0f;
            GameObject bulletGO = Instantiate(bullet, shootPoint.transform.position, shootPoint.transform.rotation);
            GlobalBlackboard.blackboard.checkForBullets();

            BulletScript shotBullet = bulletGO.GetComponent<BulletScript>();
            shotBullet.shootBullet(BulletScript.bulletTeam.Enemy, bulletDamage, direction, bulletSpeed);
        }
    }
}
