using System;
using Unity.Behavior;
using Unity.Burst.Intrinsics;
using Unity.Properties;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToPos", story: "Moves [Agent] to [Pos] at [Speed] because the normal function is borked", category: "Action", id: "79e3bde2621f76e9dfdd8a4e3c514ade")]
public partial class MoveToPosAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> Arm;
    [SerializeReference] public BlackboardVariable<Vector3> Pos;
    [SerializeReference] public BlackboardVariable<float> Speed;
    [SerializeReference] public BlackboardVariable<EnemyBaseClass> SelfEnemy;
    private float angle;
    public float minDist = 1.75f;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        SelfEnemy.Value.movePointPos = Pos.Value;
        Vector3 Direction = Pos.Value - Agent.Value.transform.position;
        if (Mathf.Abs(Direction.x) < minDist) Direction.x = 0;
        if (Mathf.Abs(Direction.y) < minDist) Direction.y = 0;
        Direction.Normalize();
        Agent.Value.transform.position += Direction * Speed.Value * Time.deltaTime;
        if(Direction == Vector3.zero)
        {
            return Status.Success;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

