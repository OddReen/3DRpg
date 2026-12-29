using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class Wall_Door : Wall
{
    [SerializeField] AnimationCurve animationCurve;

    [SerializeField] bool isOpen = false;
    [SerializeField] bool canOpen = true;
    [SerializeField] bool canClose = false;
    [SerializeField] float speed = 1.0f;
    [SerializeField] float maxOpenAngle;
    [SerializeField] Vector3 rotationOffset;

    [Header("Read Only")]
    [SerializeField] float alpha;
    [SerializeField] bool isRotating = false;

    [Header("References")]
    [SerializeField] List<Transform> R_door;
    [SerializeField] List<Transform> L_door;

    private void Start()
    {
        Initialize();
    }

    public override List<CharacterState> GetInteractionOptions()
    {
        interactionOptions = new List<CharacterState>
        {
            new CharacterState_MoveToTarget(transform, 1.0f, new CharacterState_OpenDoor(this))
        };
        return interactionOptions;
    }

    [Button]
    public void Initialize()
    {
        if (isOpen)
        {
            if (L_door.Count > 0)
                foreach (var item in L_door)
                {
                    item.localRotation = Quaternion.Euler(rotationOffset.x, rotationOffset.y + maxOpenAngle, rotationOffset.z);
                }
            if (R_door.Count > 0)
                foreach (var item in R_door)
                {
                    item.localRotation = Quaternion.Euler(rotationOffset.x, rotationOffset.y + - maxOpenAngle, rotationOffset.z);
                }
        }
        else
        {
            if (L_door.Count > 0)
                foreach (var item in L_door)
                {
                    item.localRotation = Quaternion.Euler(rotationOffset.x, rotationOffset.y, rotationOffset.z);
                }
            if (R_door.Count > 0)
                foreach (var item in R_door)
                {
                    item.localRotation = Quaternion.Euler(rotationOffset.x, rotationOffset.y, rotationOffset.z);
                }
        }
    }

    private void Update()
    {
        if (isRotating)
        {
            foreach (var item in L_door)
            {
                RotateDoor(item, false);
            }
            foreach (var item in R_door)
            {
                RotateDoor(item, true);
            }
        }
    }

    [Button]
    public void ExecuteAction()
    {
        if (isRotating)
        {
            return;
        }

        if (isOpen && canClose)
        {
            isRotating = true;
        }
        else if (!isOpen && canOpen)
        {
            isRotating = true;
        }
    }

    public void RotateDoor(Transform InDoor, bool flipped)
    {
        float startAngle = isOpen ? maxOpenAngle : 0.0f;
        float targetAngle = isOpen ? 0.0f : maxOpenAngle;

        float startAngleA = (flipped ? -1 : 1) * startAngle;
        float targetAngleA = (flipped ? -1 : 1) * targetAngle;

        Quaternion startQuat = Quaternion.Euler(rotationOffset.x, rotationOffset.y + startAngleA, rotationOffset.z);
        Quaternion targetQuat = Quaternion.Euler(rotationOffset.x, rotationOffset.y + targetAngleA, rotationOffset.z);

        alpha += Time.deltaTime * speed;
        if (alpha >= 1.0f)
        {
            alpha = 0.0f;
            InDoor.localRotation = targetQuat;
            isRotating = false;
            isOpen = !isOpen;
        }
        else
        {
            float curveAlpha = animationCurve.Evaluate(alpha);
            InDoor.localRotation = Quaternion.Slerp(startQuat, targetQuat, curveAlpha);
        }
    }
}
