using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Blackboard
{
    //This script is used as a blackboard for mission variables and AI behaviors.
    //It should be attached to a mission manager.
    /// <summary>
    /// Player Ship Object reference
    /// </summary>
    public PlayerMovement playerObject;
    /// <summary>
    /// Mission Progress is tracked through this variable. 0 means the mission start point. 1 means the mission end point.
    /// </summary>
    [Range(0f, 1f)] public float missionProgress;
    /// <summary>
    /// The Enemy Spawn Triggers array contains values corresponding to the percent completion of a mission that waves of enemies spawn at.
    /// </summary>
    public int[] enemySpawnTriggers = new int[0];
    /// <summary>
    /// The Safe Area Triggers array contains values corresponding to the percent completion of a mission that safe areas spawn at.
    /// If a player is engaged in active combat when a safe area is reached, the mission progress stops until all enemies are defeated and the player enters the safe area.
    /// </summary>
    public int[] safeAreaTriggers = new int[0];
    /// <summary>
    /// The Debris Spawn Triggers array contains values corresponding to the percent completion of a mission that debris will spawn at.
    /// </summary>
    public int[] debrisSpawnTriggers = new int[0];

    /// <summary>
    /// An array to store all enemies currently on the field.
    /// </summary>
    public List<EnemyBaseClass> enemies = new();
    /// <summary>
    /// An array to store all turrets currently on the field.
    /// </summary>
    public List<TurretBaseClass> turrets = new();
    /// <summary>
    /// Dimensions of the turret build grid.
    /// </summary>
    public readonly Vector2 gridDimensions = new Vector2(23, 13);

    public int playerScrap;

    public GameObject[] allyBullets = new GameObject[0];
    public GameObject[] enemyBullets = new GameObject[0];
    public GameObject[] debrisBullets = new GameObject[0];
    public GameObject[] antiTargets = new GameObject[0];

    /// <summary>
    /// Play Area Clamps give the boundary coordinates for where the player can move and place turrets.
    /// </summary>
    public readonly Vector4 playAreaClamps = new Vector4(9,4, -9, -4);
    /// <summary>
    /// World Clamps give the boundary for all GameObjects.
    /// </summary>
    public readonly Vector4 worldClamps = new Vector4(20, 10, -20, -10);
    /// <summary>
    /// Dimensions of area around player where placed turrets automatically enter the follow state.
    /// </summary>
    public readonly Vector2Int followGrid = new Vector2Int(1, 1);

    //Result Screen variables
    public int kills;
    public int builds;
    public int scrapSpent;


    public void reset()
    {
        playerScrap = 10000;
        missionProgress = 0;
        turrets.Clear();
        enemies.Clear();

        allyBullets = new GameObject[0];
        enemyBullets = new GameObject[0];
        enemySpawnTriggers = new int[0];
        safeAreaTriggers = new int[0];
        debrisSpawnTriggers = new int[0];

        kills = 0;
        builds = 0;
        scrapSpent = 0;
    }
    public void checkForAllyBullets()
    {
        allyBullets = GameObject.FindGameObjectsWithTag("Bullet");
        allyBullets = allyBullets.Where(x => x != null).ToArray();
    }
    public void checkForBullets()
    {
        enemyBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        enemyBullets = enemyBullets.Where(x => x != null).ToArray();
        compileAntiTargets();
    }
    public void checkForDebris()
    {
        debrisBullets = GameObject.FindGameObjectsWithTag("Hazard");
        debrisBullets = debrisBullets.Where(x => x != null).ToArray();
        compileAntiTargets();
    }
    public void compileAntiTargets()
    {
        antiTargets = new GameObject[enemyBullets.Length+debrisBullets.Length];
        for(int i = 0; i < enemyBullets.Length; i++)
        {
            antiTargets[i] = enemyBullets[i];
        }
        if (debrisBullets.Length > 0)
        {
            for (int j = enemyBullets.Length; j < antiTargets.Length; j++)
            {
                antiTargets[j] = debrisBullets[j - enemyBullets.Length];
            }
        }
    }
    public bool spendScrap(int scrap)
    {
        if(playerScrap - scrap >= 0)
        {
            playerScrap -= scrap;
            scrapSpent += scrap;
            return true;
        }
        return false;
    }
    public void indexTurrets()
    {
        for(int i = 0; i < turrets.Count; i++)
        {
            turrets[i].turretIndex = i;
        }
    }
}
