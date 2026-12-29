using System.Collections.Generic;
using UnityEngine;

public class Item_Coin : Item
{
    [SerializeField] public int amount;
    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_StoreItem(this))
        };
        return interactionOptions;
    }
}