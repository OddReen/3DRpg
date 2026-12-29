using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class CharacterState_Eat : CharacterState
{
    private GameObject target;
    private float foodAmount;

    public CharacterState_Eat(GameObject InTarget, float InFoodAmount)
    {
        name = "Eat";
        target = InTarget;
        foodAmount = InFoodAmount;
    }

    public override void Enter(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);

        InBehaviour.characterStats.Food(InBehaviour, foodAmount);
        GameObject.Destroy(target);

        InBehaviour.ChangeState(new CharacterState_Idle());
    }

    public override void Update(CharacterBehaviour InBehaviour)
    {
        base.Update(InBehaviour);
    }

    public override void Exit(CharacterBehaviour InBehaviour)
    {
        base.Exit(InBehaviour);
    }
}
