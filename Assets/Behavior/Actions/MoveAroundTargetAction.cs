using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using static UnityEditor.PlayerSettings;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveAroundTarget", story: "[Self] moves towards and around [TargetTurret] at [Speed]", category: "Action", id: "5bb9a761130efb27eeddacbcee4017a7")]
public partial class MoveAroundTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> TargetTurret;
    [SerializeReference] public BlackboardVariable<float> speed;
    [SerializeReference] public BlackboardVariable<GameObject> shipSprite;
    [SerializeReference] public BlackboardVariable<EnemyBaseClass> SelfEnemy;
    public float minDist = .25f;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        moveTowards();

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }

    public void moveTowards()
    {
        Vector3 Direction = TargetTurret.Value.transform.position - Self.Value.transform.position;
        if (Mathf.Abs(Direction.x) < minDist) Direction.x = 0;
        if (Mathf.Abs(Direction.y) < minDist) Direction.y = 0;
        Direction.Normalize();
        Self.Value.transform.position += Direction * speed * Time.deltaTime;
        SelfEnemy.Value.movePointPos = TargetTurret.Value.transform.position;
    }
}
