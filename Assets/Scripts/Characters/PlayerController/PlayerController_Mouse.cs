using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerController_Mouse : PlayerController
{
    List<GameObject> socialButtonList = new List<GameObject>();

    public override void Enter(CharacterBehaviour_Player InBehaviour)
    {

    }

    public override void Update(CharacterBehaviour_Player InBehaviour)
    {
        if (Mouse.current == null)
            return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        bool lmbThisFrame = Mouse.current.leftButton.wasPressedThisFrame;
        bool rmbThisFrame = Mouse.current.rightButton.wasPressedThisFrame;

        if (Physics.Raycast(ray, out RaycastHit hit, InBehaviour.rayDistance, InBehaviour.groundMask, QueryTriggerInteraction.Ignore) && EventSystem.current && !EventSystem.current.IsPointerOverGameObject())
        {
            if (hit.collider.TryGetComponent<InteractableObject>(out InteractableObject hitBehaviour))
            {
                GameManager.instance.hoverHighlight.transform.position = hit.point + Vector3.up * .1f;
                // Mouse Pressed This Frame
                if (lmbThisFrame)
                {
                    ExitOptions();
                    if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, InBehaviour.navMeshSampleDistance, InBehaviour.agent.areaMask))
                    {
                        GameManager.instance.destinationHighlight.transform.position = navHit.position + Vector3.up * .1f;
                        if (InBehaviour._state != null)
                        {
                            InBehaviour.ChangeState(new CharacterState_Idle());
                        }
                        InBehaviour.ChangeState(new CharacterState_MoveTo(navHit.position, 0.1f, new CharacterState_Idle()));
                    }
                }
                //// Mouse Is Pressing
                //else if (Mouse.current.leftButton.isPressed)
                //{
                //    InBehaviour.agent.stoppingDistance = 0;
                //    if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, InBehaviour.navMeshSampleDistance, InBehaviour.agent.areaMask))
                //    {
                //        GameManager.instance.destinationHighlight.transform.position = navHit.position + Vector3.up * .1f;
                //        InBehaviour.agent.SetDestination(navHit.position);
                //    }
                //}
            }
            else if (NavMesh.SamplePosition(hit.point, out NavMeshHit navHit, InBehaviour.navMeshSampleDistance, InBehaviour.agent.areaMask))
            {
                if (lmbThisFrame)
                {
                    ExitOptions();
                    GameManager.instance.destinationHighlight.transform.position = navHit.position + Vector3.up * .1f;
                    if (InBehaviour._state != null)
                    {
                        InBehaviour.ChangeState(new CharacterState_Idle());
                    }
                    InBehaviour.ChangeState(new CharacterState_MoveTo(navHit.position, 0.1f, new CharacterState_Idle()));
                }
                else
                {
                    GameManager.instance.hoverHighlight.transform.position = navHit.position + Vector3.up * .1f;
                }
            }
        }
        if (Physics.Raycast(ray, out hit, InBehaviour.rayDistance, InBehaviour.InteractableMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.TryGetComponent<InteractableObject>(out InteractableObject hitBehaviour))
            {
                // Here highlight the interactable object

                if (rmbThisFrame)
                {
                    ExitOptions();
                    EnterOptions(InBehaviour, hit, hitBehaviour);
                }
            }
        }
    }

    public void EnterOptions(CharacterBehaviour_Player InBehaviour, RaycastHit hit, InteractableObject hitBehaviour)
    {
        GameManager.instance.interactionOptionsUI.SetActive(true);
        RectTransform rectOptionsUI = GameManager.instance.interactionOptionsUI.GetComponent<RectTransform>();
        rectOptionsUI.transform.position = Camera.main.WorldToScreenPoint(hit.point);

        List<CharacterState> characterStates = hitBehaviour.GetInteractionOptions();
        rectOptionsUI.sizeDelta = new Vector2(250.0f, (characterStates.Count * 50.0f) + 20.0f);

        GameObject gridGameobject = GameManager.instance.interactionOptionsUI.GetComponentInChildren<GridLayoutGroup>().gameObject;

        foreach (CharacterState characterState in characterStates)
        {
            GameObject newSocialButton = GameObject.Instantiate(GameManager.instance.socialButton, gridGameobject.transform);
            newSocialButton.GetComponentInChildren<TextMeshProUGUI>().text = characterState.name;
            newSocialButton.GetComponent<Button>().onClick.AddListener(() => InBehaviour.ChangeState(characterState));
            newSocialButton.GetComponent<Button>().onClick.AddListener(() => ExitOptions());
            socialButtonList.Add(newSocialButton);
        }
    }
    public void ExitOptions()
    {
        if (socialButtonList.Count > 0)
        {
            foreach (GameObject item in socialButtonList)
            {
                GameObject.Destroy(item);
            }
            socialButtonList.Clear();
        }
        if (GameManager.instance.interactionOptionsUI)
        {
            GameManager.instance.interactionOptionsUI.SetActive(false);
        }
    }
    public override void Exit(CharacterBehaviour_Player InBehaviour)
    {

    }
}