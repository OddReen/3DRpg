using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] public List<CharacterState> interactionOptions = new List<CharacterState>();

    public virtual List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {

        };
        return interactionOptions;
    }
}