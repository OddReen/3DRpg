using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetClosestAsTarget", story: "Set closest as target", category: "Action", id: "8c7ee51f5a305d1e1933b7889a1ad3ac")]
public partial class Action_SetClosestAsTarget : Action
{
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<List<GameObject>> PotentialTargetList;

    protected override Status OnStart()
    {
        List<GameObject> potentialTargetList = PotentialTargetList;

        if (potentialTargetList.Count == 0)
            return Status.Failure;

        GameObject chair = null;
        float minDist = float.MaxValue;
        foreach (var item in potentialTargetList)
        {
            if (item.Equals(Agent.Value.gameObject))
            {
                continue;
            }
            float newDist = Vector3.Distance(Agent.Value.transform.position, item.transform.position);
            if (newDist < minDist)
            {
                minDist = newDist;
                chair = item;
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

