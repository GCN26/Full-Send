using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "LostTargetTurret", story: "[Self] no longer has [TargetTurret]", category: "Conditions", id: "f36ef6fc79681a35540bdd07e8d3ddac")]
public partial class LostTargetTurretCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> TargetTurret;

    public override bool IsTrue()
    {
        if (TargetTurret.Value == null) return true;
        else return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
