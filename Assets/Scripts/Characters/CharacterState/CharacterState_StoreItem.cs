using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

public class CharacterState_StoreItem : CharacterState
{
    Item item;
    public CharacterState_StoreItem(Item InItem)
    {
        name = "Grab";
        item = InItem;
    }

    public override void Enter(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);
        GameManager.instance.InventoryAdd(InBehaviour, item);
        item.gameObject.SetActive(false);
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
