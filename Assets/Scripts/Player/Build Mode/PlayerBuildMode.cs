using UnityEngine;

public class PlayerBuildMode : MonoBehaviour
{
    public MissionManager missionManager;
    public Blackboard blackboard;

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
    public int[] EscortCosts = { 50, 100, 150, 100, 150, 200 };
    [SerializeField]
    private EscortBaseClass baseEscort;
    [SerializeField]
    private EscortTurret turretEscort;
    [SerializeField]
    private EscortTurret rocketEscort;
    [SerializeField]
    private EscortTurret antiAirEscort;
    [SerializeField]
    private EscortRepair repairEscort;

    public EscortTypes currentSelection = EscortTypes.Base;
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
                    if (blackboard.spendScrap(EscortCosts[0]))
                    {
                        EscortBaseClass escort = Instantiate(baseEscort, vec3Coords, Quaternion.identity);
                        escort = adjustEscort(escort, "Escort_Base", coordinates);
                        addEscortToArray(escort);
                    }
                    break;
                case EscortTypes.Turret:
                    if (blackboard.spendScrap(EscortCosts[1]))
                    {
                        EscortTurret escortTurret = Instantiate(turretEscort, vec3Coords, Quaternion.identity);
                        escortTurret = (EscortTurret)adjustEscort(escortTurret, "Escort_Turret", coordinates);
                        addEscortToArray(escortTurret);
                    }
                    break;
                case EscortTypes.Rocket:
                    if (blackboard.spendScrap(EscortCosts[2]))
                    {
                        EscortTurret escortRocket = Instantiate(rocketEscort, vec3Coords, Quaternion.identity);
                        escortRocket = (EscortTurret)adjustEscort(escortRocket, "Escort_Rocket", coordinates);
                        addEscortToArray(escortRocket);
                    }
                    break;
                case EscortTypes.Anti:
                    if (blackboard.spendScrap(EscortCosts[4]))
                    {
                        EscortTurret escortAnti = Instantiate(antiAirEscort, vec3Coords, Quaternion.identity);
                        escortAnti = (EscortTurret)adjustEscort(escortAnti, "Escort_Anti", coordinates);
                        addEscortToArray(escortAnti);
                    }
                    break;
                case EscortTypes.Repair:
                    if (blackboard.spendScrap(EscortCosts[5]))
                    {
                        EscortRepair escortRepair = Instantiate(repairEscort, vec3Coords, Quaternion.identity);
                        escortRepair = (EscortRepair)adjustEscort(escortRepair, "Escort_Repair", coordinates);
                        addEscortToArray(escortRepair);
                    }
                    break;
                default:
                    break;
            }
        }
        //Temp
        missionManager.playerScrapDisplay.text = "Scrap: " + blackboard.playerScrap;
    }
    private EscortBaseClass[] addEscortToArray(EscortBaseClass escort)
    {
        EscortBaseClass[] newArray = new EscortBaseClass[blackboard.escorts.Length + 1];
        for(int i = 0; i < blackboard.escorts.Length; i++)
        {
            newArray[i] = blackboard.escorts[i];
        }
        newArray[newArray.Length-1] = escort;
        blackboard.escorts = newArray;
        return blackboard.escorts;
    }

    private EscortBaseClass adjustEscort(EscortBaseClass escort, string name, Vector2 coords)
    {
        escort.gameObject.name = name;
        escort.escortPosition = coords;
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
        for (int i = 0; i < blackboard.escorts.Length; i++)
        {
            if (blackboard.escorts[i].escortPosition == position) return false;
        }
        return true;
    }
    public void selectEscortType(int type)
    {
        currentSelection = (EscortTypes)type;
    }
}
