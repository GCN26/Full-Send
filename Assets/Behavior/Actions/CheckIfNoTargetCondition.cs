using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckIfNoTarget", story: "[TargetTurret] is null", category: "Conditions", id: "f4480a4122485e5c5b1c80ecf91f08c6")]
public partial class CheckIfNoTargetCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Transform> TargetTurret;

    public override bool IsTrue()
    {
        return TargetTurret.Value == null;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
