using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Action_SitInChair", story: "[Self] Sits In Chair", category: "Action", id: "3a5cf4bc7bf0571af50b847c084a8116")]
public partial class Action_SitInChairAction : Action
{
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Self;
    [SerializeReference] public BlackboardVariable<Interactable_Chair> Target;

    private CharacterBehaviour sittingAgent;
    private Interactable_Chair occupiedChair;
    private bool wasSat;

    protected override Status OnStart()
    {
        wasSat = false;

        sittingAgent = Self.Value;
        occupiedChair = Target.Value;

        if (sittingAgent == null || occupiedChair == null)
            return Status.Failure;

        if (occupiedChair.ocuppied)
            return Status.Failure;

        occupiedChair.ocuppied = true;
        wasSat = true;
        sittingAgent.agent.enabled = false;

        sittingAgent.animator.CrossFade("SatInChair", .1f);

        Vector3 rotate = new Vector3( 0f, occupiedChair.transform.rotation.eulerAngles.y, 0f );

        sittingAgent.transform.SetPositionAndRotation( occupiedChair.transform.position, Quaternion.Euler(rotate) );

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (!wasSat)
            return;

        wasSat = false;

        if (occupiedChair != null)
            occupiedChair.ocuppied = false;

        if (sittingAgent != null && sittingAgent.agent != null)
            sittingAgent.agent.enabled = true;

        sittingAgent.PlayMovementStance();
    }
}