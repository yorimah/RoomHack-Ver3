using UnityEngine;
using Cysharp.Threading.Tasks;
public class MoveState : IEnemyState
{
    private EnemyBase enemy;

    private Rigidbody2D enemyRigidBody;

    private float flipTimer = 0;

    private float flipInterval = 1;

    private int direction = 1;

    private PlayerCheck playerCheck;
    public MoveState(EnemyBase _enemy)
    {
        enemy = _enemy;
        enemyRigidBody = enemy.GetComponent<Rigidbody2D>();
        playerCheck = enemy.playerCheck;
    }

    public void Enter()
    {
        flipTimer = 0;

        flipInterval = 1;

        direction = Random.value < 0.5f ? -1 : 1;
    }

    public void Execute()
    {
        if (playerCheck.PlayerRayHitCheack(enemy.transform, enemy.GetObstacleMask(),enemy.PlayerPosition))
        {
            enemy.ChangeState(EnemyStateType.Shot);
            return;
        }
        Vector2 nowPosition = enemy.transform.position;
        flipTimer += GameTimer.Instance.GetScaledDeltaTime();
        if (flipTimer >= flipInterval)
        {
            direction = Random.value < 0.5f ? -1 : 1;
            flipTimer = 0f;
        }

        Vector2 center = enemy.PlayerPosition;
        Vector2 dir = nowPosition - center;

        Vector2 emDir = new Vector2(-dir.y, dir.x);
        Vector2 nextPos = (nowPosition + (emDir * direction));

        // 障害物チェック
        Vector2 directionToNext = (nextPos - nowPosition).normalized;
        float checkDistance = 1f;

        RaycastHit2D hit = Physics2D.Raycast(nowPosition, directionToNext, checkDistance, enemy.GetObstacleMask());
        //Debug.DrawRay(nowPosition, directionToNext * checkDistance, Color.blue);
        if (hit.collider != null)
        {
            direction *= -1;
            flipTimer = 0f;
            enemyRigidBody.linearVelocity = Vector2.zero;
            return;
        }
        // Rigidbody2Dで移動
        enemyRigidBody.linearVelocity = directionToNext.normalized * enemy.moveSpeed * GameTimer.Instance.GetCustomTimeScale();

        enemy.transform.rotation = MoveForwadRotation(nextPos);
    }

    public void Exit()
    {

    }

    public Quaternion MoveForwadRotation(Vector3 _nextPos)
    {
        Vector3 nextPos = _nextPos;
        Vector2 direction = nextPos - enemy.transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
        return targetRotation;
    }
}

