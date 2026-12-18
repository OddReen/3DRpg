using Unity.Behavior;
using UnityEngine;

public class CharacterBehaviour_NPC : CharacterBehaviour
{
    public BehaviorGraphAgent behaviorGraphAgent;

    void Start()
    {
        behaviorGraphAgent = GetComponent<BehaviorGraphAgent>();
        //ChangeState(new CharacterState_MoveToTarget(GameObject.FindGameObjectWithTag("Player").transform, 1.0f, new CharacterState_Attack(GameObject.FindGameObjectWithTag("Player"))));
    }
    private void Update()
    {
        //_state?.Update(this);
        ApplyAnimation(agent.velocity);
    }
}
