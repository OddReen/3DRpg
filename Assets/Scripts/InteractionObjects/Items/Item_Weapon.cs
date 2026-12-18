using System.Collections.Generic;
using UnityEngine;

public class Item_Weapon : Item
{
    [SerializeField] public int movementStance;
    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_SheatheToggle(true, gameObject))
        };
        return interactionOptions;
    }
}