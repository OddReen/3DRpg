using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

[Serializable] public class Inventory
{
    [SerializeField] public GameObject rightWeapon;

    [SerializeField] public List<GameObject> items;
}
[Serializable] public class CharacterSlots
{
    [SerializeField] public Transform leftHandSlot;
    [SerializeField] public Transform rightHandSlot;
    [SerializeField] public Transform holsterSlot;

    [SerializeField] public GameObject head;
    [SerializeField] public GameObject torso;
    [SerializeField] public GameObject arms;
    [SerializeField] public GameObject legs;
    [SerializeField] public GameObject feet;
}
public abstract class CharacterBehaviour : InteractableObject
{
    [Header("Character Data")]
    [SerializeField] public CharacterSlots characterSlots;
    [SerializeField] public Inventory inventory;

    [Header("References")]
    public Animator animator;
    public NavMeshAgent agent;
    public TextMeshProUGUI currentTextState;

    [Header("Movement")]
    public float currentSpeed = 1f;
    public float walkSpeed = 1f;
    public float sprintSpeed = 1f;
    public float animationSmoothSpeed = 1f;
    public bool isSprinting = false;
    public int movementStanceIndex = 0;
    public float rotationSpeed = 2.5f;

    private Vector3 currentAnimationVelocity;

    [Header("State")]
    public CharacterState _state;
    public GameObject interactionTarget;

    [Header("Holster")]
    public bool inCombatStance = false;

    [Header("Follow")]
    public float followMaxDistance;
    public float followStoppingDistance;

    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_Attack(gameObject)),
            new CharacterState_Follow(transform, 1.0f, 3.0f),
            new CharacterState_Idle()
        };
        return interactionOptions;
    }
    public enum MovementStance
    {
        Movement_Default,
        Movement_Punch,
        Movement_Weapon
    }
    public MovementStance movementStance;
    public void SetMovementStance(MovementStance InMovementStance)
    {
        movementStance = InMovementStance;
    }
    public void PlayMovementStance()
    {
        switch (movementStance)
        {
            case MovementStance.Movement_Default:
                animator.CrossFade(MovementStance.Movement_Default.ToString(), .1f);
                break;
            case MovementStance.Movement_Punch:
                animator.CrossFade(MovementStance.Movement_Punch.ToString(), .1f);
                break;
            case MovementStance.Movement_Weapon:
                animator.CrossFade(MovementStance.Movement_Weapon.ToString(), .1f);
                break;
            default:
                break;
        }
    }
    public void ApplyAnimation(Vector3 InVelocity)
    {
        Vector3 velocityTarget = transform.InverseTransformDirection(InVelocity).normalized;
        if (isSprinting)
        {
            velocityTarget *= 2;
        }
        currentAnimationVelocity = Vector3.MoveTowards(currentAnimationVelocity, velocityTarget, Time.deltaTime * animationSmoothSpeed);

        animator.SetFloat("VelocityY", currentAnimationVelocity.z);
        animator.SetFloat("VelocityX", currentAnimationVelocity.x);
        animator.SetFloat("VelocityMultiplier", Mathf.Max(1.0f, velocityTarget.magnitude));

    }
    public bool HasArrived()
    {
        if (agent.pathPending)
            return false;

        return agent.remainingDistance <= agent.stoppingDistance;
    }
    public void RotateToMoveDirection()
    {
        Vector3 lookAt = agent.desiredVelocity.normalized;
        lookAt = new Vector3(lookAt.x, 0f, lookAt.z).normalized;
        gameObject.transform.LookAt(transform.position + lookAt);
    }
    public void RotateToMoveDirectionSmoothed(Vector3 InDirection)
    {
        Vector3 lookAtTarget = new Vector3(InDirection.x, 0f, InDirection.z).normalized;
        Vector3 lookAt = Vector3.RotateTowards(agent.transform.forward, lookAtTarget, Time.deltaTime * rotationSpeed, 0.0f);

        gameObject.transform.LookAt(transform.position + lookAt);
    }
    public void ChangeState(CharacterState InState)
    {
        _state?.Exit(this);
        _state = InState;
        _state?.Enter(this);
    }

}