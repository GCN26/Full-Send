using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PrefabSpawnScript : MonoBehaviour
{
    public List<EnemyBaseClass> enemyList;
    private void OnEnable()
    {
        this.transform.DetachChildren();
        Destroy(this.gameObject);
    }
}
