using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    CharacterBehaviour characterBehaviour;

    public float currentBlood = 100.0f;
    public float maxBlood = 100.0f;

    [SerializeField] public BodyData bodyData;

    [SerializeField] public bool isDead;

    void Start()
    {
        characterBehaviour = GetComponent<CharacterBehaviour>();
    }
    public void Damage(float InAmount)
    {
        if (isDead)
        {
            return;
        }
        currentBlood -= InAmount;
        if (currentBlood <= 0.0f)
        {
            characterBehaviour.animator.CrossFade("Die", .1f);
            isDead = true;
            if (characterBehaviour is CharacterBehaviour_NPC characterBehaviour_NPC)
            {
                characterBehaviour_NPC.behaviorGraphAgent.SetVariableValue<bool>("isDead", isDead);
                characterBehaviour_NPC.behaviorGraphAgent.Restart();
                characterBehaviour_NPC.behaviorGraphAgent.enabled = false;
            }
            for (int i = 0; i < GameManager.instance.npcs.Count; i++)
            {
                if (GameManager.instance.npcs[i].Equals(characterBehaviour.gameObject))
                {
                    GameManager.instance.npcs.RemoveAt(i);
                }
            }
            return;
        }
        characterBehaviour.animator.CrossFade("TakeDamage", .1f);
    }
}
