using UnityEngine;
public class GroundEnemyParalyzedState : GroundEnemyState
{
    public GroundEnemyParalyzedState(GroundEnemyStateMachine.EnemyState key) : base(key){}
     public override void OnEnter()
    {
        targetEnemy.Body.linearVelocityX = 0.0f;
        Debug.Log("Paralyzed State entered!");
    }
    public override void UpdateState()
    {
        if (!targetEnemy.IsParalyzed)
        {
            if (targetEnemy.IsThreatened)
            {
                stateMachine.QueueNextState(
                    GroundEnemyStateMachine.EnemyState.Threatened
                );
            }
            else
            {
                stateMachine.QueueNextState(
                    GroundEnemyStateMachine.EnemyState.Patrol
                );
            }
        }
    }

    public override void UpdatePhysics()
    {
        targetEnemy.Body.linearVelocityX = 0.0f;
    }

    public override void OnExit()
    {
    }
}