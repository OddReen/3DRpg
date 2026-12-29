public class CharacterState_OpenDoor : CharacterState
{
    Wall_Door wall_Door;

    public CharacterState_OpenDoor(Wall_Door InWall_Door)
    {
        wall_Door = InWall_Door;
        name = "Open Door";
    }

    public override void Enter(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);
        wall_Door.ExecuteAction();
        InBehaviour.ChangeState(new CharacterState_Idle());
    }

    public override void Update(CharacterBehaviour InBehaviour)
    {
        base.Update(InBehaviour);
    }
    public override void Exit(CharacterBehaviour InBehaviour)
    {
        base.Enter(InBehaviour);
    }
}
