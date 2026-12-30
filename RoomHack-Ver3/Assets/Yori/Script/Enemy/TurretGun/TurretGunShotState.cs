using UnityEngine;
using Cysharp.Threading.Tasks;
public class TurretGunShotState : IEnemyState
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

    // 射撃用スクリプト
    private BulletGeneratar bulletGeneratar;

    // 汎用タイマー
    private float timer;
    // Player情報
    private PlayerCheck playerCheck;

    public TurretGunShotState(EnemyBase _enemy)
    {
        enemy = _enemy;
        EnemyRigidBody2D = enemy.GetComponent<Rigidbody2D>();

        bulletGeneratar = enemy.gameObject.GetComponent<BulletGeneratar>();

        // プレイヤー情報初期化
        playerCheck = enemy.playerCheck;
    }
    public void Enter()
    {
        shotSection = ShotSection.aim;
        timer = 0;
    }

    public void Execute()
    {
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
                    timer += GameTimer.Instance.GetScaledDeltaTime();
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
                if (enemy.shotIntervalTime <= timer)
                {
                    // プレイヤーが射線上にいたら射撃へ
                    // いなかったら移動へ
                    if (playerCheck.PlayerRayHitCheack(enemy.transform, enemy.GetObstacleMask(),enemy.PlayerPosition))
                    {
                        timer = 0;
                        shotSection = ShotSection.shot;
                    }
                    else
                    {
                        timer = 0;
                        enemy.ChangeState(EnemyStateType.Move);
                    }
                }
                else
                {
                    timer += GameTimer.Instance.GetScaledDeltaTime();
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