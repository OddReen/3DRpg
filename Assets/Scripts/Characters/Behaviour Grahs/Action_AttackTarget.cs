using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackTarget", story: "[Self] Attack [Target]", category: "Action", id: "01ef1c44d4bab9f61592842e3bbca19f")]
public partial class Action_AttackTarget : Action
{
    [SerializeReference] public BlackboardVariable<List<CharacterBehaviour>> HostileList;
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Self;
    [SerializeReference] public BlackboardVariable<CharacterBehaviour> Target;
    [SerializeReference] public BlackboardVariable<float> localHitTime;
    [SerializeReference] public float globalHitTime;
    [SerializeReference] public float animationDuration;
    [SerializeReference] public bool hasHit;
    [SerializeReference] public float currentCooldown;
    [SerializeReference] public BlackboardVariable<float> maxCooldown;

    protected override Status OnStart()
    {
        HostileList.Value = GameManager.instance.npcs;
        Self.Value.transform.LookAt(Target.Value.transform, Vector3.up);
        Self.Value.characterStats.Stamina(Self.Value, -30.0f);
        currentCooldown = maxCooldown.Value;

        switch (Self.Value.movementStance)
        {
            case CharacterBehaviour.MovementStance.Movement_Default:
                break;
            case CharacterBehaviour.MovementStance.Movement_Punch:
                Self.Value.animator.CrossFade("Attack_Punch", .1f);
                break;
            case CharacterBehaviour.MovementStance.Movement_Weapon:
                Self.Value.animator.CrossFade("Attack_Sword", .1f);
                break;
            default:
                break;
        }
        Self.Value.animator.Update(0.0f);

        localHitTime.Value = .5f;
        globalHitTime = Time.time + localHitTime;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0.0f)
        {
            return Status.Success;
        }

        if (!hasHit && Time.time >= globalHitTime)
        {
            hasHit = true;
            if (Target.Value.TryGetComponent<CharacterBehaviour>(out CharacterBehaviour characterBehaviour))
            {
                characterBehaviour.characterStats.Blood(characterBehaviour, -30.0f);
                if (characterBehaviour is CharacterBehaviour_NPC characterBehaviour_NPC)
                {
                    characterBehaviour_NPC.behaviorGraphAgent.GetVariable<List<GameObject>>("HostileList", out BlackboardVariable<List<GameObject>> hostileList);

                    bool isInHostileList = false;
                    foreach (var item in hostileList.Value)
                    {
                        if (item.Equals(Self.Value))
                        {
                            isInHostileList = true;
                            break;
                        }
                    }
                    if (!isInHostileList)
                    {
                        hostileList.Value.Add(Self.Value.gameObject);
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

