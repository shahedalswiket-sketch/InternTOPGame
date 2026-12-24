/// <summary>Walks straight at the player and hurts on touch.</summary>
public class MeleeChaser : Enemy
{
    protected override void Tick(float deltaTime)
    {
        State = EnemyState.Chase;
        WalkToTarget(stats.moveSpeed);
    }
}
