using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Action_Die", story: "[Self] Dies", category: "Action", id: "bdca223b4f94b62f7deb04d47b056bfe")]
public partial class Action_Die : Action
{
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Self;

    protected override Status OnStart()
    {
        Self.Value.animator.CrossFade("Die", .1f);
        if (Self.Value is CharacterBehaviour_NPC characterBehaviour_NPC)
        {
            characterBehaviour_NPC.behaviorGraphAgent.enabled = false;
            characterBehaviour_NPC.characterStats.healthUI.gameObject.SetActive(false);
        }
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

