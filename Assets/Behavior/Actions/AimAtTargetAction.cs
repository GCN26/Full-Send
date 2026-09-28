using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AimAtTarget", story: "Rotate [Self]'s [Arm] to face [Target] | [direction]", category: "Action", id: "b14e960dcd897f9f64e0515278668e91")]
public partial class AimAtTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Transform> Arm;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeReference] public BlackboardVariable<Vector3> direction;
    private float angle;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        RotateToFace();
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
    protected void RotateToFace()
    {
        var heading = Target.Value.position - Self.Value.transform.position;
        direction.Value = heading / heading.magnitude;
        angle = Vector3.Angle(direction.Value, Vector3.up) * -(heading.x / Mathf.Abs(heading.x));
        Arm.Value.localEulerAngles = new(0, 0, angle);
    }
}

