using System.Collections.Generic;
using UnityEngine;

public class Item_Weapon : Item
{
    [SerializeField] public CharacterBehaviour.MovementStance movementStance;

    [SerializeField] public float cutDamage;
    [SerializeField] public float bluntDamage;
    [SerializeField] public float range;

    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_StoreItem(this)),
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_SheatheToggle(true, this))
        };
        return interactionOptions;
    }
}