using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckIfTargetTurret", story: "[Agent] has [TargetTurret]", category: "Conditions", id: "2c300165184328bd5b064b1cfe5de6f2")]
public partial class CheckIfTargetTurretCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Transform> TargetTurret;

    public override bool IsTrue()
    {
        if (TargetTurret.Value == null) return false;
        else return true;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
