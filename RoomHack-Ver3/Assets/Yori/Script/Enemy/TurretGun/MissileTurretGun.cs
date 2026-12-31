using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class MissileTurretGun : EnemyBase
{
    [Inject]
    Missile.Factory missileFactory;
    private MissileShotState missileShotState;

    public void Start()
    {
        moveSpeed = 0;
        playerCheck = new PlayerCheck();
        missileShotState = new MissileShotState(this, missileFactory);

        states = new Dictionary<EnemyStateType, IEnemyState>()
    {
        { EnemyStateType.Idle, new IdleState(this) },
        { EnemyStateType.Move, new TurretGunMoveState(this) },
        { EnemyStateType.Shot, missileShotState },
        { EnemyStateType.Die, new DieState(this) },
    };
        statetype = EnemyStateType.Idle;
        currentState = states[statetype];

        cantHackToolType = new List<ToolType> { };
    }

    protected override void Update()
    {
        if (statetype != EnemyStateType.Shot)
        {
            float dt = GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime;
            missileShotState?.TickCooldown(dt);
        }
        base.Update();
    }
}
