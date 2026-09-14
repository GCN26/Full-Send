using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard = new();
    //Testing
    public GameObject gridObject;
    //Get list of used coordinates 
    void Start()
    {
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    void Update()
    {
        
    }
}
