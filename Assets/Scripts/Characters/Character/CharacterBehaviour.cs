using System;
using System.Collections.Generic;
using TMPro;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[Serializable]
public class Inventory
{
    [SerializeField] public Item rightWeapon;

    [SerializeField] public List<Item> items;
    [SerializeField] public int maxItems;

    public void Init()
    {
        while (items.Count < maxItems)
            items.Add(null);
    }
}
[Serializable] public class CharacterSlots
{
    [SerializeField] public Transform leftHandSlot;
    [SerializeField] public Transform rightHandSlot;
    [SerializeField] public Transform holsterSlot;
}
[Serializable] public class CharacterStats
{
    public string name = "";

    [SerializeField] public bool isDead;

    [Header("Blood")]
    [SerializeField] public float currentBlood;
    [SerializeField] public float maxBlood = 100.0f;

    [Header("Stamina")]
    [SerializeField] public float currentStamina;
    [SerializeField] public float maxStamina = 100.0f;
    [SerializeField] public float staminaRecoveryRate;

    [Header("Rest")]
    [SerializeField] public float currentRest;
    [SerializeField] public float maxRest = 100.0f;

    [Header("Food")]
    [SerializeField] public float currentFood;
    [SerializeField] public float maxFood = 100.0f;
    [SerializeField] public float hungerRate;

    [Header("Stress")]
    [SerializeField] public float currentStress;
    [SerializeField] public float maxStress = 100.0f;

    [Header("Stats")]
    // Blunt modifier
    [SerializeField] public float strength;
    // Cut modifier
    [SerializeField] public float dexterity;
    // Blood modifier
    [SerializeField] public float constitution;
    // Speed modifier, Dodge modifier
    [SerializeField] public float agility;
    // Speech Check modifier
    [SerializeField] public float charisma;

    [Header("Body Data")]
    [SerializeField] public BodyData bodyData;

    [Header("References")]
    [SerializeField] public Image healthUI;
    [SerializeField] public Image bloodUI;
    [SerializeField] public Image staminaUI;
    [SerializeField] public Image restUI;
    [SerializeField] public Image foodUI;
    [SerializeField] public Image stressUI;

    public void Init(CharacterBehaviour InCharacterBehaviour)
    {
        currentBlood = maxBlood;
        currentStamina = maxStamina;
        InCharacterBehaviour.behaviorGraphAgent.SetVariableValue<float>("Stamina", currentStamina);
        currentRest = maxRest;
        currentFood = maxFood;
        currentStress = maxStress;
    }
    public void Update(CharacterBehaviour InCharacterBehaviour)
    {
        Stamina(InCharacterBehaviour, Time.deltaTime * staminaRecoveryRate);
        Food(InCharacterBehaviour, Time.deltaTime * hungerRate);
    }
    public void Blood(CharacterBehaviour InCharacterBehaviour, float amount)
    {
        if (isDead)
        {
            return;
        }
        currentBlood += amount;
        if (bloodUI)
        {
            bloodUI.fillAmount = currentBlood / maxBlood;
        }
        if (currentBlood <= 0.0f)
        {
            currentBlood = 0.0f;
            isDead = true;
            if (InCharacterBehaviour is CharacterBehaviour_NPC characterBehaviour_NPC)
            {
                characterBehaviour_NPC.behaviorGraphAgent.SetVariableValue<bool>("isDead", isDead);
                characterBehaviour_NPC.behaviorGraphAgent.Restart();
            }
            for (int i = 0; i < GameManager.instance.npcs.Count; i++)
            {
                if (GameManager.instance.npcs[i].Equals(InCharacterBehaviour.gameObject))
                {
                    GameManager.instance.npcs.RemoveAt(i);
                }
            }
            return;
        }
        else if (currentBlood > maxBlood)
        {
            currentBlood = maxBlood;
        }
        InCharacterBehaviour.animator.CrossFade("TakeDamage", .1f);
    }
    public void Stamina(CharacterBehaviour InCharacterBehaviour, float amount)
    {
        currentStamina += amount;
        if (currentStamina <= 0.0f)
        {
            //currentStamina = 0.0f;
        }
        else if (currentStamina > maxStamina)
        {
            currentStamina = maxStamina;
        }
        InCharacterBehaviour.behaviorGraphAgent.SetVariableValue<float>("Stamina", currentStamina);
        staminaUI.fillAmount = currentStamina / maxStamina;
    }
    public void Food(CharacterBehaviour InCharacterBehaviour, float amount)
    {
        currentFood += amount;
        if (currentFood <= 0.0f)
        {
            currentFood = 0.0f;
        }
        else if (currentFood > maxFood)
        {
            currentFood = maxFood;
        }
        InCharacterBehaviour.behaviorGraphAgent.SetVariableValue<float>("Food", currentFood);
        if (foodUI)
        {
            foodUI.fillAmount = currentFood / maxFood;
        }
    }
}
public abstract class CharacterBehaviour : InteractableObject
{
    [Header("Character Data")]
    [SerializeField] public CharacterSlots characterSlots;
    [SerializeField] public Inventory inventory;
    [SerializeField] public CharacterStats characterStats;

    [Header("References")]
    public BehaviorGraphAgent behaviorGraphAgent;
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

    public void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        behaviorGraphAgent = GetComponent<BehaviorGraphAgent>();
        characterStats.Init(this);
        inventory.Init();
    }
    public void Update()
    {
        characterStats?.Update(this);
    }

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

    }
    public bool HasArrived()
    {
        if (agent.pathPending)
            return false;

        return agent.remainingDistance <= agent.stoppingDistance;
    }
    public void RotateToDirection(Vector3 InDirection)
    {
        Vector3 lookAt = InDirection;
        lookAt = new Vector3(lookAt.x, 0f, lookAt.z).normalized;
        gameObject.transform.LookAt(transform.position + lookAt);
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