using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToTarget", story: "[Self] Move To [Target]", category: "Action", id: "62233eacacbcb92a003340170ea1be86")]
public partial class Action_MoveToTarget : Action
{
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> stoppingDistance;

    protected override Status OnStart()
    {
        if (Target.Value == null)
            return Status.Failure;
        Self.Value.PlayMovementStance();
        Self.Value.agent.stoppingDistance = stoppingDistance;
        Self.Value.agent.SetDestination(Target.Value.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Self.Value.agent.pathPending)
            return Status.Running;

        if (Self.Value.agent.pathStatus == NavMeshPathStatus.PathComplete)
        {
            Self.Value.RotateToMoveDirectionSmoothed(Self.Value.agent.velocity.normalized);

            Self.Value.agent.SetDestination(Target.Value.transform.position);

            if (Self.Value.HasArrived())
            {
                return Status.Success;
            }
        }
        else
        {
            return Status.Failure;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

