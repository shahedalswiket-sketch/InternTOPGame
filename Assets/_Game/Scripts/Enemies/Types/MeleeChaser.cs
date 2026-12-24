public class MeleeChaser : Enemy
{
    protected override void Tick(float deltaTime)
    {
        State = EnemyState.Chase;
        WalkToTarget(stats.moveSpeed);
    }
}
