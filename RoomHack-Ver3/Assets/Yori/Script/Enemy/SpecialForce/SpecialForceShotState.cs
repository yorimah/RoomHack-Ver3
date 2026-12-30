using UnityEngine;
using Cysharp.Threading.Tasks;
public class SpecialForceShotState : IEnemyState
{
    private EnemyBase enemy;

    // GunData

    // ShotSection
    private int shotNum = 0;
    enum ShotSection
    {
        aim,
        shot,
        shotInterval,
        sum
    }
    private ShotSection shotSection;

    private Rigidbody2D enemyRigidBody2D;

    private BulletGeneratar bulletGeneratar;

    private float timer;
    // Player情報
    private PlayerCheck playerCheck;
    public SpecialForceShotState(EnemyBase _enemy)
    {
        enemy = _enemy;
        enemyRigidBody2D = enemy.GetComponent<Rigidbody2D>();

        // GunData初期化

        bulletGeneratar = enemy.gameObject.GetComponent<BulletGeneratar>();

        // プレイヤー情報初期化
        playerCheck = enemy.playerCheck;
    }
    float nowHP;
    public void Enter()
    {
        shotSection = ShotSection.aim;
        timer = 0;
        shotNum = 0;
        nowHP = enemy.NowHitPoint;
        enemy.diffusionRate = enemy.minDiffusionRate;
    }

    public void Execute()
    {
        if (nowHP != enemy.NowHitPoint)
        {
            enemy.ChangeState(EnemyStateType.Move);
            return;
        }
        playerCheck.RotationFoward(enemy.transform, enemy.PlayerPosition);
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
                if (enemy.NOWBULLET <= 0)
                {
                    enemy.ChangeState(EnemyStateType.Move);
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

                    enemy.NOWBULLET--;
                    shotNum++;
                    shotSection++;
                }
                break;
            case ShotSection.shotInterval:
                timer += GameTimer.Instance.GetScaledDeltaTime();
                if (enemy.shotIntervalTime <= timer)
                {
                    timer = 0;
                    if (shotNum >= enemy.shotRate)
                    {
                        shotNum = 0;
                        enemy.ChangeState(EnemyStateType.Move);
                    }
                    else
                    {
                        shotSection = ShotSection.shot;
                    }
                }
                break;
            default:
                break;
        }
    }

    public void Exit()
    {
        timer = 0;
    }
}