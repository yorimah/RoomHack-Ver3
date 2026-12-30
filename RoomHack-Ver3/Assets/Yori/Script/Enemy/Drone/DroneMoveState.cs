using UnityEngine;
using Cysharp.Threading.Tasks;

public class DroneMoveState : IEnemyState
{
    private PlayerCheck playerCheck;
    private EnemyBase enemy;

    private float flipTimer = 0;

    private float flipInterval = 1;

    private int direction = 1;
    private float moveDire;
    private Rigidbody2D enemyRigidBody2D;

    public DroneMoveState(EnemyBase _enemy)
    {
        enemy = _enemy;
        playerCheck = enemy.playerCheck;
        enemyRigidBody2D = enemy.GetComponent<Rigidbody2D>();
    }
    public void Enter()
    {
        moveDire = Random.value < 0.5f ? -1 : 1;
        direction = Random.value < 0.5f ? -1 : 1;
       // SeManager.Instance.Play("Drone");
    }

    public void Execute()
    {
        playerCheck.RotationFoward(enemy.transform,enemy.PlayerPosition);
        // レイを飛ばして射線が通たらショットに遷移
        if (playerCheck.PlayerRayHitCheack(enemy.transform, enemy.GetObstacleMask(),enemy.PlayerPosition))
        {
            enemy.ChangeState(EnemyStateType.Shot);
            return;
        }
        Vector2 nowPosition = enemy.transform.position;
        flipTimer += GameTimer.Instance.GetScaledDeltaTime();
        if (flipTimer >= flipInterval)
        {
            //SeManager.Instance.StopImmediately("Drone");
            //SeManager.Instance.Play("Drone");
            moveDire = Random.value < 0.5f ? -1 : 1;
            direction = Random.value < 0.5f ? -1 : 1;
            flipTimer = 0f;
        }
        Vector2 moveXY = moveDire < 0.5f ? new Vector2(1, 0) : new Vector2(0, 1);

        Vector2 emDir = moveXY;
        Vector2 nextPos = (nowPosition + (emDir * direction));

        // 障害物チェック
        Vector2 directionToNext = (nextPos - nowPosition).normalized;
        float checkDistance = 1f;

        RaycastHit2D hit = Physics2D.Raycast(nowPosition, directionToNext, checkDistance, enemy.GetObstacleMask());
        if (hit.collider != null)
        {
            direction *= -1;
            moveDire = Random.value < 0.5f ? -1 : 1;
            flipTimer = 0f;
            enemyRigidBody2D.linearVelocity = Vector2.zero;
            return;
        }
        // Rigidbody2Dで移動
        enemyRigidBody2D.linearVelocity = directionToNext.normalized * enemy.moveSpeed * GameTimer.Instance.GetCustomTimeScale();
    }

    public void Exit()
    {

    }
}