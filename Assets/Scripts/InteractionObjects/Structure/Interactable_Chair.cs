using System.Collections.Generic;

public class Interactable_Chair : InteractableObject
{
    public bool ocuppied = false;

    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f,new CharacterState_SitInChair(this))
        };
        return interactionOptions;
    }
}