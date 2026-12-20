using UnityEngine;

public class CharacterState_MoveToTarget : CharacterState
{
    private Transform target;
    private CharacterState behaviourOnArrival;
    private float stoppingDistance;

    public CharacterState_MoveToTarget(Transform InTarget, float InStoppingDistance, CharacterState InBehaviourOnArrival)
    {
        if (InBehaviourOnArrival != null)
        {
            name = InBehaviourOnArrival.name;
        }
        //name = "MoveToTarget";
        target = InTarget;
        stoppingDistance = InStoppingDistance;
        behaviourOnArrival = InBehaviourOnArrival;
    }

    public override void Enter(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);
        GameManager.instance.destinationHighlight.SetActive(true);
        InBehaviour.PlayMovementStance();
        InBehaviour.agent.stoppingDistance = stoppingDistance;
        InBehaviour.agent.SetDestination(target.position);
    }

    public override void Update(CharacterBehaviour InBehaviour)
    {
        base.Update(InBehaviour);

        if (target == null)
            return;

        InBehaviour.RotateToMoveDirectionSmoothed(InBehaviour.agent.velocity.normalized);

        InBehaviour.agent.SetDestination(target.position);

        if (InBehaviour.HasArrived())
        {
            InBehaviour.ChangeState(behaviourOnArrival);
        }
    }
    public override void Exit(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);
        GameManager.instance.destinationHighlight.SetActive(false);
    }
}