using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeBool", story: "Flips [Bool]", category: "Action", id: "dff410a51586b642aa404337ba928ff0")]
public partial class ChangeBoolAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> Bool;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Bool.Value = !Bool.Value;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

