using UnityEngine;

public class CharacterState_SheatheToggle : CharacterState
{
    private GameObject target;
    private bool sheathe;

    public CharacterState_SheatheToggle(bool InSheathe, GameObject InTarget)
    {
        name = "SheatheToggle";

        target = InTarget;
        sheathe = InSheathe;
    }

    public override void Enter(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);

        if (InBehaviour.inventory.rightWeapon == null)
        {
            InBehaviour.inventory.rightWeapon = target;
        }

        if (target == null)
        {
            target = InBehaviour.inventory.rightWeapon;
        }

        Transform slot = sheathe ? InBehaviour.characterSlots.holsterSlot : InBehaviour.characterSlots.rightHandSlot;

        target.transform.SetParent(slot);
        target.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.Euler(Vector3.zero));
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