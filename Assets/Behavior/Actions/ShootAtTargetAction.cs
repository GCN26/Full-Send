using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ShootAtTarget", story: "[SelfEnemy] shoots at [TargetTurret] | [RateOfFire] | [Direction]", category: "Action", id: "e739018a4f475b5f19349d6c511e4b1a")]
public partial class ShootAtTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyBaseClass> SelfEnemy;
    [SerializeReference] public BlackboardVariable<Transform> TargetTurret;
    [SerializeReference] public BlackboardVariable<float> RateOfFire;
    [SerializeReference] public BlackboardVariable<Vector3> Direction;
    private float shootTimer;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (TargetTurret.Value != null)
        {
            SelfEnemy.Value.direction = Direction;
            shootTimer += Time.deltaTime * UnityEngine.Random.Range(.25f, 1.15f);
        }
        else if (TargetTurret.Value == null)
        {
            shootTimer = 0;
        }

        if (shootTimer >= 1 / RateOfFire)
        {
            shootTimer = 0;
            SelfEnemy.Value.direction = TargetTurret.Value.position - SelfEnemy.Value.transform.position;
            SelfEnemy.Value.OnFire();
        }

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }

}

