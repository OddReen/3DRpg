using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Is List Not Empty ", story: "[List] not empty", category: "Conditions", id: "69a487669816dea3fdb236c031d141ba")]
public partial class Condition_IsListNotEmpty : Condition
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> List;

    public override bool IsTrue()
    {
        return List.Value != null && List.Value.Count > 0;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
