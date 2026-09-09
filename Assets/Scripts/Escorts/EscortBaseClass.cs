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

    /// <summary>
    /// Coordinates for the Escort. - TODO: Calculate swapping positions between placement states.
    /// </summary>
    public Vector2 escortPosition;

    public EscortBaseClass(Vector2 escortPosition)
    {
        this.escortPosition = escortPosition;
    }

    void Start()
    {
        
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
    }
}
