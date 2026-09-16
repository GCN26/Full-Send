using UnityEngine;

public class PlayerBuildMode : MonoBehaviour
{
    public MissionManager missionManager;
    public Blackboard blackboard;
    public EscortBaseClass[] escorts;

    public BuildModeGrid gridObject;
    public BuildModeGrid[] buildGrid = new BuildModeGrid[220];
    public Transform buildGridParent;

    public enum EscortTypes
    {
        Base,
        Turret,
        Rocket,
        Grapple,
        Anti,
        Repair
    }
    [SerializeField]
    private EscortBaseClass baseEscort;
    [SerializeField]
    private EscortTurret turretEscort;
    [SerializeField]
    private EscortTurret rocketEscort;
    void Start()
    {
        blackboard = missionManager.blackboard;
        spawnGrid();
    }

    private void OnEnable()
    {
       buildGridParent.gameObject.SetActive(true);
    }
    private void OnDisable()
    {
        buildGridParent.gameObject.SetActive(false);
    }

    public void placeEscort(EscortTypes escortType, Vector2 coordinates)
    {
        //Iterate through all escorts in array to see if coordinates are already in use. 
        if (checkArrayForPos(coordinates))
        {
            Vector3 vec3Coords = new(coordinates.x, coordinates.y, 0);
            switch (escortType)
            {
                case EscortTypes.Base:
                    EscortBaseClass escort = Instantiate(baseEscort, vec3Coords, Quaternion.identity);
                    escort = adjustEscort(escort, "Guh", coordinates);
                    addEscortToArray(escort);
                    break;
                case EscortTypes.Turret:
                    EscortTurret escortTurret = Instantiate(turretEscort, vec3Coords, Quaternion.identity);
                    escortTurret = (EscortTurret)adjustEscort(escortTurret, "Guh", coordinates);
                    addEscortToArray(escortTurret);
                    break;
                case EscortTypes.Rocket:
                    EscortTurret escortRocket = Instantiate(rocketEscort, vec3Coords, Quaternion.identity);
                    escortRocket = (EscortTurret)adjustEscort(escortRocket, "Guh", coordinates);
                    addEscortToArray(escortRocket);
                    break;
                default:
                    break;
            }
        }
    }
    private EscortBaseClass[] addEscortToArray(EscortBaseClass escort)
    {
        EscortBaseClass[] newArray = new EscortBaseClass[escorts.Length + 1];
        for(int i = 0; i < escorts.Length; i++)
        {
            newArray[i] = escorts[i];
        }
        newArray[newArray.Length-1] = escort;
        escorts = newArray;
        return escorts;
    }

    private EscortBaseClass adjustEscort(EscortBaseClass escort, string name, Vector2 coords)
    {
        escort.gameObject.name = name;
        escort.escortPosition = coords;
        escort.missionManager = missionManager;
        return escort;
    }
    public void spawnGrid()
    {
        int count = 0;
        for (int i = 0; i < blackboard.gridDimensions.x; i++)
        {
            for (int j = 0; j < blackboard.gridDimensions.y; j++)
            {
                BuildModeGrid gridTile = Instantiate(gridObject.gameObject,buildGridParent).GetComponent<BuildModeGrid>();
                buildGrid[count] = gridTile;
                gridTile.mainScript = this;
                count++;
                gridTile.transform.position = new Vector3(i - ((float)blackboard.gridDimensions.x / 2) + .5f, j - ((float)blackboard.gridDimensions.y / 2) + .5f, 0);
            }
        }
    }
    public bool checkArrayForPos(Vector2 position)
    {
        for (int i = 0; i < escorts.Length; i++)
        {
            if (escorts[i].escortPosition == position) return false;
        }
        return true;
    }

    public void forceTurretsToShoot()
    {
        for(int i = 0;i < escorts.Length; i++)
        {
            escorts[i].OnFire();
        }
    }
}
