using UnityEngine;
using Cysharp.Threading.Tasks;

public class DroneShotState : IEnemyState
{
    private EnemyBase enemy;

    private float flipTimer = 0;

    private float flipInterval = 1;

    private int direction = 1;
    private float moveDire;
    private Rigidbody2D enemyRigidBody2D;
    private PlayerCheck playerCheck;
    enum ShotSection
    {
        aim,
        shot,
        shotInterval,
        sum
    }
    private ShotSection shotSection;

    private BulletGeneratar bulletGeneratar;

    private float timer;
    public DroneShotState(EnemyBase _enemy)
    {
        enemy = _enemy;
        playerCheck = enemy.playerCheck;
        enemyRigidBody2D = enemy.GetComponent<Rigidbody2D>();

        bulletGeneratar = enemy.gameObject.GetComponent<BulletGeneratar>();

    }
    public void Enter()
    {
        shotSection = ShotSection.aim;
        timer = 0f;
        flipTimer = 0f;
        moveDire = Random.value < 0.5f ? -1 : 1;
        direction = Random.value < 0.5f ? -1 : 1;
    }

    public void Execute()
    {
        if (!playerCheck.PlayerRayHitCheack(enemy.transform, enemy.GetObstacleMask(),enemy.PlayerPosition))
        {
            enemy.ChangeState(EnemyStateType.Move);
            return;
        }
        Vector2 nowPosition = enemy.transform.position;
        flipTimer += GameTimer.Instance.GetScaledDeltaTime();
        if (flipTimer >= flipInterval)
        {
            moveDire = Random.value < 0.5f ? -1 : 1;
            direction = Random.value < 0.5f ? -1 : 1;
            flipTimer = 0f;
        }
        if (shotSection != ShotSection.aim)
        {
            Vector2 moveXY = moveDire < 0.5f ? new Vector2(1, 0) : new Vector2(0, 1);
            Vector2 nextPos = nowPosition + (moveXY * direction);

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
            }
            else
            {
                // Rigidbody2Dで移動
                enemyRigidBody2D.linearVelocity = directionToNext.normalized * enemy.moveSpeed * GameTimer.Instance.GetCustomTimeScale() / 2;
            }
        }

        playerCheck.RotationFoward(enemy.transform,enemy.PlayerPosition);
        // 発射レートを設定しその後、発射秒数を決定する。
        switch (shotSection)
        {
            case ShotSection.aim:

                enemyRigidBody2D.linearVelocity = Vector2.zero;
                timer += GameTimer.Instance.GetScaledDeltaTime();
                if (enemy.aimTime <= timer)
                {
                    shotSection++;
                    timer = 0;
                }
                break;
            case ShotSection.shot:
                if (enemy.MAXBULLET > 0 && enemy.NOWBULLET <= 0)
                {
                    enemy.ChangeState(EnemyStateType.Reload);
                    return;
                }
                if (enemy.shotIntervalTime >= 100)
                {
                    shotSection++;
                }
                else
                {
                    // 拡散率加算
                    enemy.diffusionRate += enemy.recoil;
                    // 拡散率を固定、下限enemy.minDiffusionRate、上限 enemy.maxDiffusionRate
                    enemy.diffusionRate = Mathf.Clamp(enemy.diffusionRate, enemy.minDiffusionRate, enemy.maxDiffusionRate);
                    // 射撃
                    bulletGeneratar.GunFire(enemy.bulletSpeed, enemy.hitDamegeLayer, enemy.stoppingPower, enemy.diffusionRate);

                    if (enemy.MAXBULLET > 0)
                    {
                        enemy.NOWBULLET--;
                    }
                    shotSection++;
                }
                break;
            case ShotSection.shotInterval:
                timer += GameTimer.Instance.GetScaledDeltaTime();
                if (enemy.shotIntervalTime <= timer)
                {
                    timer = 0;
                    shotSection = ShotSection.shot;
                }
                break;
            default:
                break;
        }
    }

    public void Exit()
    {

    }
}