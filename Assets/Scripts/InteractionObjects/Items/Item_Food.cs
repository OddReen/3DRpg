using System.Collections.Generic;
using UnityEngine;

public class Item_Food : Item
{
    [SerializeField] public float foodPoints = 50.0f;
    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_StoreItem(this)),
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_Eat(gameObject, foodPoints))
        };
        return interactionOptions;
    }
}