using UnityEngine;

public class EscortBaseClass : MonoBehaviour
{
    public MissionManager missionManager;
    public enum escortPlacementState
    {
        stationary,
        followPlayer
    }
    public escortPlacementState placementState;

    [SerializeField]
    [Range(0, 100)]
    private int health;

    /// <summary>
    /// Coordinates for the Escort. - TODO: Calculate swapping positions between placement states.
    /// </summary>
    public Vector2 escortPosition;

    public EscortBaseClass(Vector2 escortPosition)
    {
        this.escortPosition = escortPosition;
    }

    void Update()
    {
        if(placementState == escortPlacementState.stationary)
        {
            
        }
        else if(placementState == escortPlacementState.followPlayer)
        {
            if(missionManager.blackboard.playerObject.movementVector != Vector3.zero) gameObject.transform.position += missionManager.blackboard.playerObject.followVector.normalized * missionManager.blackboard.playerObject.moveSpeed;
        }
        if (health <= 0)
        {
            escortDeath();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            BulletScript bullet = collision.GetComponent<BulletScript>();

            if (bullet.team == BulletScript.bulletTeam.Enemy)
            {
                health -= bullet.damage;

                Destroy(bullet.gameObject);
            }
        }
    }
    //Function will execute when escort's health is below or at zero.
    private void escortDeath()
    {
        Debug.Log("Escort Killed");
        Destroy(gameObject);
        return;
    }
}
