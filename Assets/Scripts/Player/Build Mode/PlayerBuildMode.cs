using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBuildMode : MonoBehaviour
{
    public MissionManager missionManager;
    public Blackboard blackboard;
    private PlayerMovement player;

    public BuildModeGrid gridObject;
    public BuildModeGrid[] buildGrid = new BuildModeGrid[299];
    public Transform buildGridParent;
    public BuildModeGrid[] playerBuildGrid = new BuildModeGrid[25];
    public Transform playerBuildGridParent;

    public bool playerBuildMode;

    public enum TurretTypes
    {
        Base,
        Turret,
        Rocket,
        Grapple,
        Anti,
        Repair,
        Heavy,
        Shield,
        Cannon,
        Harvest,
        Stun
    }
    [System.NonSerialized] public int[] TurretCosts = { 50, 100, 150, 100, 150, 200, 120, 100, 200, 200, 100 };
    [SerializeField] private TurretBaseClass baseTurret;
    [SerializeField] private TurretTurret turretTurret;
    [SerializeField] private TurretTurret rocketTurret;
    [SerializeField] private TurretGrapple grappleTurret;
    [SerializeField] private TurretAnti antiAirTurret;
    [SerializeField] private TurretRepair repairTurret;
    [SerializeField] private TurretTurret heavyTurret;
    [SerializeField] private TurretShieldBreaker antiShieldTurret;
    [SerializeField] private TurretCannon cannonTurret;
    [SerializeField] private TurretHarvester harvesterTurret;
    [SerializeField] private TurretTurret stunTurret;

    public TurretTypes currentSelection = TurretTypes.Base;

    public GlobalBlackboard.ShipCard currentShip;
    public TurretMenu tMenu;

    public EventReference lowScrapSound, placeSound;

    [SerializeField] private MoneySpent costDisplay;

    void Start()
    {
        player = this.gameObject.GetComponent<PlayerMovement>();

        ////PLAYER INPUT
        //player.inputs.Player.PrevTurret.performed += prevTurret;
        //player.inputs.Player.NextTurret.performed += nextTurret;

        blackboard = GlobalBlackboard.blackboard;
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

    public void placeTurret(TurretTypes turretType, Vector2Int coordinates)
    {
        //Iterate through all turrets in array to see if coordinates are already in use. 
        if (checkArrayForPos(coordinates))
        {
            TurretBaseClass turretRef = null;
            Vector3 vec3Coords = new(coordinates.x, coordinates.y, 0);
            switch (turretType)
            {
                case TurretTypes.Base:
                    if (blackboard.spendScrap(TurretCosts[0]))
                    {
                        TurretBaseClass turret = Instantiate(baseTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[0], vec3Coords);
                        turret = adjustTurret(turret, "Turret_Base", coordinates);
                        turretRef = turret;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Turret:
                    if (blackboard.spendScrap(TurretCosts[1]))
                    {
                        TurretTurret turretTurretR = Instantiate(turretTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[1], vec3Coords);
                        turretTurretR = (TurretTurret)adjustTurret(turretTurretR, "Turret_Turret", coordinates);
                        turretRef = turretTurretR;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Rocket:
                    if (blackboard.spendScrap(TurretCosts[2]))
                    {
                        TurretTurret turretRocket = Instantiate(rocketTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[2], vec3Coords);
                        turretRocket = (TurretTurret)adjustTurret(turretRocket, "Turret_Rocket", coordinates);
                        turretRef = turretRocket;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Grapple:
                    if (blackboard.spendScrap(TurretCosts[3]))
                    {
                        TurretGrapple turretGrapple = Instantiate(grappleTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[3], vec3Coords);
                        turretGrapple = (TurretGrapple)adjustTurret(turretGrapple, "Turret_Grapple", coordinates);
                        turretRef = turretGrapple;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Anti:
                    if (blackboard.spendScrap(TurretCosts[4]))
                    {
                        TurretAnti turretAnti = Instantiate(antiAirTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[4], vec3Coords);
                        turretAnti = (TurretAnti)adjustTurret(turretAnti, "Turret_Anti", coordinates);
                        turretRef = turretAnti;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Repair:
                    if (blackboard.spendScrap(TurretCosts[5]))
                    {
                        TurretRepair turretRepair = Instantiate(repairTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[5], vec3Coords);
                        turretRepair = (TurretRepair)adjustTurret(turretRepair, "Turret_Repair", coordinates);
                        turretRef = turretRepair;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Heavy:
                    if (blackboard.spendScrap(TurretCosts[6]))
                    {
                        TurretTurret turretTurretH = Instantiate(heavyTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[6], vec3Coords);
                        turretTurretH = (TurretTurret)adjustTurret(turretTurretH, "Turret_HeavyTurret", coordinates);
                        turretRef = turretTurretH;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Shield:
                    if (blackboard.spendScrap(TurretCosts[7]))
                    {
                        TurretShieldBreaker turretTurretAS = Instantiate(antiShieldTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[7], vec3Coords);
                        turretTurretAS = (TurretShieldBreaker)adjustTurret(turretTurretAS, "Turret_AntiShield", coordinates);
                        turretRef = turretTurretAS;
                    }
                    else lowScrapFunc();
                        break;
                case TurretTypes.Cannon:
                    if (blackboard.spendScrap(TurretCosts[8]))
                    {
                        TurretCannon turretTurretC = Instantiate(cannonTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[8], vec3Coords);
                        turretTurretC = (TurretCannon)adjustTurret(turretTurretC, "Turret_Cannon", coordinates);
                        turretRef = turretTurretC;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Harvest:
                    if (blackboard.spendScrap(TurretCosts[9]))
                    {
                        TurretHarvester turretTurretH = Instantiate(harvesterTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[9], vec3Coords);
                        turretTurretH = (TurretHarvester)adjustTurret(turretTurretH, "Turret_Harvester", coordinates);
                        turretRef = turretTurretH;
                    }
                    else lowScrapFunc();
                    break;
                case TurretTypes.Stun:
                    if (blackboard.spendScrap(TurretCosts[10]))
                    {
                        TurretTurret turretTurretSt = Instantiate(stunTurret, vec3Coords, Quaternion.identity);
                        spendFunc(TurretCosts[10], vec3Coords);
                        turretTurretSt = (TurretTurret)adjustTurret(turretTurretSt, "Turret_Stun", coordinates);
                        turretRef = turretTurretSt;
                    }
                    else lowScrapFunc();
                    break;
                default:
                    break;
            }
            if (turretRef != null)
            {
                turretRef.turretIndex = GlobalBlackboard.shipDeck.IndexOf(currentShip);

                blackboard.builds++;
                blackboard.turrets.Add(turretRef);
                //blackboard.indexTurrets();
                turretRef.turretIndex = GlobalBlackboard.shipDeck.IndexOf(currentShip);
                //If turret is placed within range of player specified in blackboard
                if (turretRef.turretPosition-player.currentPos == player.playerShipOffset)
                {
                    turretRef.spawnProc = false;
                    turretRef.placementState = TurretBaseClass.turretPlacementState.followPlayer;
                }
                currentShip.deployed = true;
            }

            currentShip = null;
            tMenu.cancelTurretPlacement();
        }
    }
    private void lowScrapFunc()
    {
        FMODSFXManager.instance.PlayOneShot(lowScrapSound, transform.position);
    }
    private void spendFunc(int cost, Vector2 pos)
    {
        MoneySpent money = Instantiate(costDisplay,pos,Quaternion.identity);
        money.setText("-" + cost.ToString() + " Scr",Color.red);
        FMODSFXManager.instance.PlayOneShot(placeSound, transform.position);
    }

    private TurretBaseClass adjustTurret(TurretBaseClass turret, string name, Vector2Int coords)
    {
        turret.gameObject.name = name;
        turret.turretTypeStr = name;
        turret.turretPosition = coords;

        //Get values from ship deck selection
        turret.health = currentShip.hp;
        turret.maxHealth = currentShip.hp;
        turret.baseRange = GlobalBlackboard.baseTurrets[currentShip.typeInt].range;
        turret.range = currentShip.range;
        turret.baseROF = GlobalBlackboard.baseTurrets[currentShip.typeInt].rateOfFire;
        turret.rateOfFire = currentShip.rateOfFire;

        if(turret is TurretTurret)
        {
            TurretTurret tTurret = (TurretTurret)turret;
            tTurret.bulletDamage = Mathf.CeilToInt(currentShip.bulletDamage);
            tTurret.bulletSpeed = currentShip.bulletSpeed;
            tTurret.splashAOE = currentShip.aoeScale; //Only used for rocket but I don't think theres any real harm to setting it for others
            tTurret.stunBulletTime = currentShip.stunTimer;
            return tTurret;
        }
        else if(turret is TurretGrapple)
        {
            TurretGrapple gTurret = (TurretGrapple)turret;
            gTurret.targetCount = currentShip.targetCount;
            //Pull speed?
            return gTurret;
        }
        else if(turret is TurretAnti)
        {
            TurretAnti aTurret = (TurretAnti)turret;
            aTurret.bulletDamage = Mathf.CeilToInt(currentShip.bulletDamage);
            aTurret.targetCount = currentShip.targetCount;
            return aTurret;
        }
        else if(turret is TurretRepair)
        {
            TurretRepair rTurret = (TurretRepair)turret;
            rTurret.radius.gameObject.transform.localScale = Vector3.one * currentShip.aoeScale;
            return rTurret;
        }
        else if (turret is TurretCannon)
        {
            TurretCannon cTurret = (TurretCannon)turret;
            cTurret.bulletDamage = Mathf.CeilToInt(currentShip.bulletDamage);
            cTurret.bulletSpeed = currentShip.bulletSpeed;
            return cTurret;
        }
        else if(turret is TurretHarvester)
        {
            TurretHarvester hTurret = (TurretHarvester)turret;
            return hTurret;
        }
        else if (turret is TurretShieldBreaker)
        {
            TurretShieldBreaker sbTurret = (TurretShieldBreaker)turret;
            sbTurret.damageArea.transform.localScale = Vector3.one * currentShip.aoeScale;
            return sbTurret;
        }

        return turret;
    }
    public void spawnGrid()
    {
        int count = 0;
        for (int i = 0; i < blackboard.gridDimensions.x; i++)
        {
            for (int j = 0; j < blackboard.gridDimensions.y; j++)
            {
                BuildModeGrid gridTile = Instantiate(gridObject.gameObject, buildGridParent).GetComponent<BuildModeGrid>();
                buildGrid[count] = gridTile;
                gridTile.mainScript = this;
                count++;
                gridTile.transform.position = new Vector3(i - ((float)blackboard.gridDimensions.x / 2) + .5f, j - ((float)blackboard.gridDimensions.y / 2) + .5f, 0);
            }
        }
    }
    public void spawnPlayerGrid()
    {
        int count = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                BuildModeGrid gridTile = Instantiate(gridObject.gameObject, playerBuildGridParent).GetComponent<BuildModeGrid>();
                playerBuildGrid[count] = gridTile;
                gridTile.mainScript = this;
                count++;
                gridTile.transform.position = new Vector3(i - 2f, j - 2f, 0);
            }
        }
        playerBuildGrid[13] = null;
    }
    public bool checkArrayForPos(Vector2 position)
    {
        if (position == player.currentPos) return false;
        if (position == player.currentPos + (player.playerShipOffset * 2)) return false;
        for (int i = 0; i < blackboard.turrets.Count; i++)
        {
            if (blackboard.turrets[i].turretPosition == position)
            {
                Debug.Log(blackboard.turrets[i].name + " already exists at " + blackboard.turrets[i].turretPosition);
                return false;
            }
        }
        return true;
    }
    public void selectTurretType(int type)
    {
        currentSelection = (TurretTypes)type;
        //TEMP
        missionManager.playerTurretDisplay.text = "Current Turret: " + (TurretTypes)type;
    }
    public void checkAllGridsForPlacement(InputAction.CallbackContext fireAction)
    {
        if (this.enabled && fireAction.performed)
        {
            foreach (BuildModeGrid gridTile in buildGrid)
            {
                if (gridTile.hovering)
                {
                    gridTile.funcClick();
                    return;
                }
            }
        }
    }
    //public void nextTurret(InputAction.CallbackContext action)
    //{

    //    //NOTE - FIX SWITCHING TO BASE CLASS
    //    int type = ((int)currentSelection + 1);
    //    if (type == 6) type = 1;
    //    selectTurretType(type);
    //}
    //public void prevTurret(InputAction.CallbackContext action)
    //{
    //    int type = ((int)currentSelection - 1);
    //    if (type == 0) type = 5;
    //    selectTurretType(type);
    //}

}