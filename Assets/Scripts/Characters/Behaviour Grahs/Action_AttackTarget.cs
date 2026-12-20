using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackTarget", story: "Attack Target", category: "Action", id: "01ef1c44d4bab9f61592842e3bbca19f")]
public partial class Action_AttackTarget : Action
{
    [SerializeReference] public BlackboardVariable<List<GameObject>> HostileList;
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Agent;
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Target;
    [SerializeReference] public BlackboardVariable<float> localHitTime;
    [SerializeReference] public float globalHitTime;
    [SerializeReference] public float animationDuration;
    [SerializeReference] public bool hasHit;

    protected override Status OnStart()
    {
        HostileList.Value = GameManager.instance.npcs;
        Agent.Value.transform.LookAt(Target.Value.transform, Vector3.up);

        switch (Agent.Value.movementStance)
        {
            case CharacterBehaviour.MovementStance.Movement_Default:
                break;
            case CharacterBehaviour.MovementStance.Movement_Punch:
                Agent.Value.animator.CrossFade("Attack_Punch", .1f);
                break;
            case CharacterBehaviour.MovementStance.Movement_Weapon:
                Agent.Value.animator.CrossFade("Attack_Sword", .1f);
                break;
            default:
                break;
        }
        Agent.Value.animator.Update(0.0f);

        localHitTime.Value = .5f;
        globalHitTime = Time.time + localHitTime;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        AnimatorStateInfo stateInfo = Agent.Value.animator.GetCurrentAnimatorStateInfo(0);

        if (Agent.Value.animator.IsInTransition(0))
        {
            stateInfo = Agent.Value.animator.GetNextAnimatorStateInfo(0);
        }

        if (stateInfo.normalizedTime >= .99f)
        {
            return Status.Success;
        }

        if (!hasHit && Time.time >= globalHitTime)
        {
            hasHit = true;
            if (Target.Value.TryGetComponent<CharacterBehaviour>(out CharacterBehaviour characterBehaviour))
            {
                characterBehaviour.healthSystem.Damage(30.0f);
                if (characterBehaviour is CharacterBehaviour_NPC characterBehaviour_NPC)
                {
                    characterBehaviour_NPC.behaviorGraphAgent.GetVariable<List<GameObject>>("HostileList", out BlackboardVariable<List<GameObject>> hostileList);

                    bool isInHostileList = false;
                    foreach (var item in hostileList.Value)
                    {
                        if (item.Equals(Agent.Value))
                        {
                            isInHostileList = true;
                            break;
                        }
                    }
                    if (!isInHostileList)
                    {
                        hostileList.Value.Add(Agent.Value.gameObject);
                        characterBehaviour_NPC.behaviorGraphAgent.SetVariableValue<List<GameObject>>("HostileList", hostileList);
                    }
                    characterBehaviour_NPC.behaviorGraphAgent.Restart();
                }
            }
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
        hasHit = false;
        base.OnEnd();
    }
}

