using NUnit.Framework;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class CharacterBehaviour_NPC : CharacterBehaviour
{
    void Update()
    {
        base.Update();
        ApplyAnimation(agent.velocity);
    }
}