using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Nearby Chair Has Target", story: "Set Chair Near [Self] As Target", category: "Action", id: "a6f4b3168fb5e3f2a07276f34f41b417")]
public partial class Action_SetNearbyChairHasTarget : Action
{
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Self;
    [SerializeReference] public BlackboardVariable<Interactable_Chair> Target;

    protected override Status OnStart()
    {
        List<Interactable_Chair> chairs = GameManager.instance.chairs;

        if (chairs.Count == 0)
            return Status.Failure;

        Interactable_Chair chair = null;
        float minDist = float.MaxValue;
        for (int i = 0; i < chairs.Count; i++)
        {
            if (!chairs[i].ocuppied)
            {
                float newDist = Vector3.Distance(Self.Value.transform.position, chairs[i].transform.position);
                if (newDist < minDist)
                {
                    minDist = newDist;
                    chair = chairs[i];
                }
            }
        }

        Target.Value = chair;

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

