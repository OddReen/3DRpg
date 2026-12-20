using NUnit.Framework;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class CharacterBehaviour_NPC : CharacterBehaviour
{
    public BehaviorGraphAgent behaviorGraphAgent;

    void Start()
    {
        behaviorGraphAgent = GetComponent<BehaviorGraphAgent>();
        behaviorGraphAgent.SetVariableValue<List<GameObject>>("HostileList", GameManager.instance.npcs);
    }
    private void Update()
    {
        ApplyAnimation(agent.velocity);
    }
}
