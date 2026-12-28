using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class CharacterState_Attack : CharacterState
{
    private GameObject target;

    private float localHitTime;
    private float globalHitTime;

    bool hasHit = false;

    public CharacterState_Attack(GameObject InTarget)
    {
        name = "Attack";
        target = InTarget;
    }

    public override void Enter(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);

        InBehaviour.transform.LookAt(target.transform, Vector3.up);

        switch (InBehaviour.movementStance)
        {
            case CharacterBehaviour.MovementStance.Movement_Default:
                break;
            case CharacterBehaviour.MovementStance.Movement_Punch:
                InBehaviour.animator.CrossFade("Attack_Punch", .1f);
                break;
            case CharacterBehaviour.MovementStance.Movement_Weapon:
                InBehaviour.animator.CrossFade("Attack_Sword", .1f);
                break;
            default:
                break;
        }
        InBehaviour.animator.Update(0.0f);

        localHitTime = .5f;
        globalHitTime = Time.time + localHitTime;
    }

    public override void Update(CharacterBehaviour InBehaviour)
    {
        base.Update(InBehaviour);

        AnimatorStateInfo stateInfo = InBehaviour.animator.GetCurrentAnimatorStateInfo(0);

        if (InBehaviour.animator.IsInTransition(0))
        {
            stateInfo = InBehaviour.animator.GetNextAnimatorStateInfo(0);
        }

        if (stateInfo.normalizedTime >= .99f)
        {
            InBehaviour.ChangeState(new CharacterState_Idle());
            return;
        }

        if (!hasHit && Time.time >= globalHitTime)
        {
            hasHit = true;
            if (target.TryGetComponent<CharacterBehaviour>(out CharacterBehaviour characterBehaviour))
            {
                InBehaviour.characterStats.Stamina(InBehaviour, -30.0f);
                characterBehaviour.characterStats.Blood(characterBehaviour, -30.0f);
                if (characterBehaviour is CharacterBehaviour_NPC characterBehaviour_NPC)
                {
                    characterBehaviour_NPC.behaviorGraphAgent.GetVariable<List<GameObject>>("HostileList", out BlackboardVariable<List<GameObject>> hostileList);

                    bool isInHostileList = false;
                    foreach (var item in hostileList.Value)
                    {
                        if (item.Equals(InBehaviour))
                        {
                            isInHostileList = true;
                            break;
                        }
                    }
                    if (!isInHostileList)
                    {
                        hostileList.Value.Add(InBehaviour.gameObject);
                        characterBehaviour_NPC.behaviorGraphAgent.SetVariableValue<List<GameObject>>("HostileList", hostileList);
                    }
                    characterBehaviour_NPC.behaviorGraphAgent.Restart();
                }
            }
        }
    }

    public override void Exit(CharacterBehaviour InBehaviour)
    {
        base.Exit(InBehaviour);
    }
}
