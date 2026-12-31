using UnityEngine;

public class MissileShotState : IEnemyState
{
    private EnemyBase enemy;
    enum ShotSection
    {
        aim,
        shot,
        shotInterval,
        sum
    }
    private ShotSection shotSection;

    private Rigidbody2D EnemyRigidBody2D;

    // 汎用タイマー
    private float timer;
    // Player情報
    private PlayerCheck playerCheck;

    float missileCoolTime = 5;
    private float coolDownRemaining = 0f;

    Missile.Factory missileFactory;

    public MissileShotState(EnemyBase _enemy, Missile.Factory _MissileFactory)
    {
        enemy = _enemy;
        EnemyRigidBody2D = enemy.GetComponent<Rigidbody2D>();

        missileFactory = _MissileFactory;

        // プレイヤー情報初期化
        playerCheck = enemy.playerCheck;
    }

    public void TickCooldown(float dt)
    {
        if (coolDownRemaining > 0f)
        {
            coolDownRemaining = Mathf.Max(0f, coolDownRemaining - dt);
        }
    }

    public void Enter()
    {
        shotSection = coolDownRemaining > 0f ? ShotSection.shotInterval : ShotSection.aim;
        timer = 0;
    }

    public void Execute()
    {
        float dt = GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime;
        //プレイヤー方向に向く
        playerCheck.RotationFoward(enemy.transform, enemy.PlayerPosition);
        //発射レートを設定しその後、発射秒数を決定する。
        switch (shotSection)
        {
            case ShotSection.aim:
                if (enemy.aimTime <= timer)
                {
                    shotSection++;
                    timer = 0;
                }
                else
                {
                    EnemyRigidBody2D.linearVelocity = Vector2.zero;
                    timer += dt;
                }
                break;
            case ShotSection.shot:
                if (enemy.shotIntervalTime >= 100)
                {
                    shotSection++;
                }
                else
                {
                    // 射撃
                    MissileShot();
                    coolDownRemaining = missileCoolTime;

                    shotSection++;
                }
                break;
            case ShotSection.shotInterval:
                TickCooldown(dt);
                // プレイヤーが射線上にいたらクールタイム後に射撃へ
                // いなかったら移動へ（クールタイムは裏で継続）
                if (!playerCheck.PlayerRayHitCheack(enemy.transform, enemy.GetObstacleMask(), enemy.PlayerPosition))
                {
                    enemy.ChangeState(EnemyStateType.Move);
                }
                else
                {
                    if (coolDownRemaining <= 0f)
                    {
                        timer = 0;
                        shotSection = ShotSection.aim;
                    }
                }
                break;
            default:
                break;
        }
    }
    public void MissileShot()
    {
        if (missileFactory == null)
        {
            return;
        }
        Vector2 shotDirection = Quaternion.Euler(0, 0, enemy.transform.eulerAngles.z) * Vector3.up;

        missileFactory.Create(0.1f, shotDirection, enemy.getIPosition, enemy.transform.position);
    }
    public void Exit()
    {
    }
}