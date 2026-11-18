using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Blackboard keeps track of mission-specific variables that are only required in the mission scene.
/// </summary>
public class Blackboard
{
    //This script is used as a blackboard for mission variables and AI behaviors.
    //It should be attached to a mission manager.
    /// <summary>
    /// Player Ship Object reference
    /// </summary>
    public PlayerMovement playerObject;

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
    public GameObject[] allyBullets2 = new GameObject[0];
    public GameObject[] enemyBullets = new GameObject[0];
    public GameObject[] debrisBullets = new GameObject[0];
    public GameObject[] cometBullets = new GameObject[0];
    public GameObject[] antiTargets = new GameObject[0];
    public GameObject[] scrapPickups = new GameObject[0];
    public GameObject[] harvesters = new GameObject[0];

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
        turrets.Clear();
        enemies.Clear();

        allyBullets = new GameObject[0];
        enemyBullets = new GameObject[0];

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
        checkForCometDebris();
    }
    public void checkForCometDebris()
    {
        cometBullets = GameObject.FindGameObjectsWithTag("Hazard_Comet");
        cometBullets = cometBullets.Where(x => x != null).ToArray();
        compileAntiTargets();
    }
    public void compileAntiTargets()
    {
        antiTargets = new GameObject[enemyBullets.Length+debrisBullets.Length+cometBullets.Length];

        for(int i = 0; i < enemyBullets.Length; i++)
        {
            antiTargets[i] = enemyBullets[i];
        }
        for(int j = enemyBullets.Length; j < enemyBullets.Length+debrisBullets.Length; j++)
        {
            antiTargets[j] = debrisBullets[j - enemyBullets.Length];
        }
        for(int k = enemyBullets.Length+debrisBullets.Length;k < antiTargets.Length; k++)
        {
            antiTargets[k] = cometBullets[k - enemyBullets.Length - debrisBullets.Length];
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
    public void getScrap(int scrap)
    {
        playerScrap += scrap;
    }
    public void updateScrapObjects()
    {
        scrapPickups = GameObject.FindGameObjectsWithTag("Scrap");
        scrapPickups = scrapPickups.Where(x => x != null).ToArray();
    }
    public void addNewHarvester(TurretHarvester newguy)
    {
        updateHarvesters();
        GameObject[] h2 = new GameObject[harvesters.Length + 1];
        for (int i = 0; i < harvesters.Length; i++)
        {
            h2[i] = harvesters[i];
        }
        h2[h2.Length - 1] = newguy.gameObject;
        harvesters = h2;
    }
    public void updateHarvesters()
    {
        harvesters = harvesters.Where(x => x != null).ToArray();
    }
    public void indexTurrets()
    {
    }
}
