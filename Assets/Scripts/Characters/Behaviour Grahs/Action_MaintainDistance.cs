using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Action_MaintainDistance", story: "[Self] maintains distance from [Target]", category: "Action", id: "d8f900a6260aa6f4fdce7769a72e53ec")]
public partial class Action_MaintainDistance : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> distance;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!Self.Value || !Target.Value)
        {
            return Status.Failure;
        }
        CharacterBehaviour characterBehaviour = Self.Value.GetComponent<CharacterBehaviour>();

        Vector3 selfToTarget = (Target.Value.transform.position - Self.Value.transform.position).normalized;
        characterBehaviour.RotateToDirection(selfToTarget);

        Vector3 targetToSelf = (Self.Value.transform.position - Target.Value.transform.position).normalized * distance;
        characterBehaviour.agent.SetDestination(Target.Value.transform.position + targetToSelf);

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

