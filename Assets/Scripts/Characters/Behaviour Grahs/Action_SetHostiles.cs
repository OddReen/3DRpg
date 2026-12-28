using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetHostiles", story: "Set Hostiles", category: "Action", id: "474ba6803a1cfd6bda9aaacea1dc293f")]
public partial class Action_SetHostiles : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> HostileList;

    protected override Status OnStart()
    {
        HostileList.Value.Clear();
        foreach (var item in GameManager.instance.npcs)
        {
            if (item.TryGetComponent<CharacterBehaviour>(out CharacterBehaviour characterBehaviour))
            {
                if (!characterBehaviour.characterStats.isDead)
                {
                    HostileList.Value.Add(item.gameObject);
                }
            }
        }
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