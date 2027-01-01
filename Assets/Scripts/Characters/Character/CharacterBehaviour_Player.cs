using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[Serializable]
public class CameraData
{
    [SerializeField] public GameObject hoverHighlight;

    [Header("Starting Position")]
    [SerializeField] public Transform target;
    [SerializeField] public Vector3 focusOffset = new Vector3(0f, 1.2f, 0f);

    [Header("Movement Smoothing")]
    [SerializeField] public float movementSmoothTime = 0.12f;

    [Header("Camera Movement")]
    [SerializeField] public float moveSpeed = 8f;
    [SerializeField] public float sprintMultiplier = 2f;
    [SerializeField] public float navMeshSampleDistance = 1f;
    [SerializeField] public int navMeshAreaMask = NavMesh.AllAreas;

    [Header("Orbit")]
    [SerializeField] public Vector3 localOffset;
    [SerializeField] public float distance = 10f;
    [SerializeField] public float pitchAngle = 35f;
    [SerializeField] public float minPitch = 15f;
    [SerializeField] public float maxPitch = 75f;
    [SerializeField] public float rotationSensitivity = 0.2f;

    [SerializeField] public float rotationSmoothTime = 0.12f;
    [SerializeField] public float followDamping = 0.2f;
    [SerializeField] public float aimDamping = 0.15f;

    [Header("Zoom")]
    [SerializeField] public float zoomSpeed = 1.5f;
    [SerializeField] public float minDistance = 3f;
    [SerializeField] public float maxDistance = 20f;
    [SerializeField] public float zoomSmoothTime = 0.15f;
}
public class CharacterBehaviour_Player : CharacterBehaviour
{
    [Header("Behaviour")]
    public PlayerController playerController;
    public CameraBehaviour cameraBehaviour;

    [Header("References")]
    public LayerMask groundMask;
    public LayerMask interactableMask;
    public float rayDistance = 500f;
    public float navMeshSampleDistance = 2f;

    [Header("Camera")]
    public int controlerIndex = 0;

    [Header("ClickToMove")]
    public float lastTimeClicked = 0;
    public float doubleClickTimer = .25f;

    [SerializeField] public CameraData cameraData;
    [SerializeField] public GameObject socialOptions;
    [SerializeField] public GameObject socialOptionsFrontPanel;
    [SerializeField] public GameObject socialOptionPref;

    public Vector3 animationVelocity;

    void Start()
    {
        characterStats.bloodUI = GameManager.instance.bloodUI;
        characterStats.staminaUI = GameManager.instance.staminaUI;
        characterStats.stressUI = GameManager.instance.stressUI;
        characterStats.restUI = GameManager.instance.restUI;
        characterStats.foodUI = GameManager.instance.foodUI;

        UpdateController();
    }
    void Update()
    {
        base.Update();
        if (characterStats.isDead)
        {
            return;
        }
        SwitchController();
        UpdateSprint();
        InitCombat();
        animationVelocity = agent.velocity;
        playerController?.Update(this);
        cameraBehaviour?.Update(this);
        _state?.Update(this);
        ApplyAnimation(animationVelocity);
    }

    private void UpdateSprint()
    {
        if (Keyboard.current.capsLockKey.wasPressedThisFrame)
        {
            isSprinting = !isSprinting;
            if (isSprinting)
            {
                currentSpeed = sprintSpeed;
            }
            else
            {
                currentSpeed = walkSpeed;
            }
            agent.speed = currentSpeed;
        }
    }

    private void LateUpdate()
    {
        cameraBehaviour?.LateUpdate(this);
    }

    public void InitCombat()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            bool hasWeapon = inventory.rightWeapon != null;
            if (inCombatStance)
            {
                inCombatStance = false;
                if (hasWeapon)
                {
                    SetMovementStance(MovementStance.Movement_Default);
                    ChangeState(new CharacterState_SheatheToggle(true, inventory.rightWeapon));
                }
                else
                {
                    SetMovementStance(MovementStance.Movement_Default);
                }
            }
            else
            {
                inCombatStance = true;
                if (hasWeapon)
                {
                    SetMovementStance(MovementStance.Movement_Weapon);
                    ChangeState(new CharacterState_SheatheToggle(false, inventory.rightWeapon));
                }
                else
                {
                    SetMovementStance(MovementStance.Movement_Punch);
                }
            }
            PlayMovementStance();
        }
    }

    public void SwitchController()
    {
        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            controlerIndex++;
            controlerIndex = controlerIndex % 3;
            UpdateController();
        }
    }

    private void UpdateController()
    {
        switch (controlerIndex)
        {
            // Walk With WASD and Player Orbit Camera
            case 0:
                ChangeController(new PlayerController_Mouse());
                ChangeCamera(new CameraBehaviour_Orbit(false));
                break;

            // Walk With Mouse and Free Camera
            case 1:
                ChangeController(new PlayerController_Mouse());
                ChangeCamera(new CameraBehaviour_Orbit(true));
                break;

            // Walk With Mouse and Player Orbit Camera
            case 2:
                ChangeController(new PlayerController_WASD());
                ChangeCamera(new CameraBehaviour_Orbit(false));
                break;

            default:
                break;
        }
    }

    public void ChangeController(PlayerController InController)
    {
        playerController?.Exit(this);
        playerController = InController;
        playerController?.Enter(this);
    }
    public void ChangeCamera(CameraBehaviour InController)
    {
        cameraBehaviour?.Exit(this);
        cameraBehaviour = InController;
        cameraBehaviour?.Enter(this);
    }
}
