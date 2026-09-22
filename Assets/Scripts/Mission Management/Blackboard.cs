using System;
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
    [Range(0f, 1f)]
    public float missionProgress;
    /// <summary>
    /// The Enemy Spawn Triggers array contains decimal values corresponding to the percent completion of a mission that waves of enemies spawn at.
    /// </summary>
    public float[] enemySpawnTriggers = new float[0];
    /// <summary>
    /// The Safe Area Triggers array contains decimal values corresponding to the percent completion of a mission that safe areas spawn at.
    /// If a player is engaged in active combat when a safe area is reached, the mission progress stops until all enemies are defeated and the player enters the safe area.
    /// </summary>
    public float[] safeAreaTriggers = new float[0];

    /// <summary>
    /// An array to store all enemies currently on the field.
    /// </summary>
    public GameObject[] enemies = new GameObject[0];
    /// <summary>
    /// An array to store all turrets currently on the field.
    /// </summary>
    public TurretBaseClass[] turrets = new TurretBaseClass[0];

    public readonly Vector2 gridDimensions = new Vector2(23, 13);

    public int playerScrap;

    public GameObject[] allyBullets = new GameObject[0];
    public GameObject[] enemyBullets = new GameObject[0];

    /// <summary>
    /// Play Area Clamps give the boundary coordinates for where the player can move and place turrets.
    /// </summary>
    public readonly Vector4 playAreaClamps = new Vector4(9,4, -9, -4);
    /// <summary>
    /// World Clamps give the boundary for all GameObjects.
    /// </summary>
    public readonly Vector4 worldClamps = new Vector4(20, 10, -20, -10);

    public void reset()
    {
        turrets = new TurretBaseClass[0];
        enemies = new GameObject[0];
        allyBullets = new GameObject[0];
        enemyBullets = new GameObject[0];
        enemySpawnTriggers = new float[0];
    }
    public void checkForEnemies()
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemies = enemies.Where(x => x != null).ToArray();
    }
    //public void checkForTurrets()
    //{
    //    turrets = GameObject.FindGameObjectsWithTag("Turret");
    //    turrets = turrets.Where(x => x != null).ToArray();
    //}
    public void checkForAllyBullets()
    {
        allyBullets = GameObject.FindGameObjectsWithTag("Bullet");
        allyBullets = allyBullets.Where(x => x != null).ToArray();
    }
    public void checkForBullets()
    {
        enemyBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        enemyBullets = enemyBullets.Where(x => x != null).ToArray();
    }
    public bool spendScrap(int scrap)
    {
        if(playerScrap - scrap >= 0)
        {
            playerScrap -= scrap;
            return true;
        }
        return false;
    }
}
