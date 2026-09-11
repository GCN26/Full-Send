using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public Blackboard blackboard = new();
    //Testing
    public GameObject gridObject;
    public EscortBaseClass shipObject;
    public EscortBaseClass[] escorts;
    void Start()
    {
        blackboard.playerObject = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        //spawnShip(new(3, 5));
        //spawnShip(new(9, 2));
    }

    void Update()
    {
        
    }

    public void spawnGrid()
    {
        for (int i = 0; i < blackboard.gridDimensions.x; i++)
        {
            for(int j = 0;j< blackboard.gridDimensions.y; j++)
            {
                GameObject gridTile = Instantiate(gridObject);
                gridTile.transform.position = new Vector3(i-((float)blackboard.gridDimensions.x / 2)+.5f, j - ((float)blackboard.gridDimensions.y / 2) + .5f, 0);
            }
        }
    }
    public void spawnShip(Vector2 coords)
    {
        EscortBaseClass ship = Instantiate(shipObject);
        ship.transform.position = new(coords.x,coords.y,0);
        ship.escortPosition = coords;
    }
}
