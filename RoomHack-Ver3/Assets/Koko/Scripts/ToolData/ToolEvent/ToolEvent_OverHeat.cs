using System.Collections;
using UnityEngine;

public class ToolEvent_OverHeat : ToolEventBase, IToolEvent_Target, IToolEvent_Time, IToolEvent_Attack
{
    // IToolEventBase_Target
    public GameObject hackTargetObject { get; set; }
    public void Tracking(GameObject _gameObject)
    {
        if (_gameObject == null) return;
        this.transform.position = _gameObject.transform.position;
        this.transform.localEulerAngles = _gameObject.transform.localEulerAngles;
    }

    // IToolEvent_Time
    public float setTime { get; set; } = 5;
    public float timer { get; set; } = 0;

    // IToolEvent_Attack
    public IDamageable damageable { get; set; }
    public int damage { get; set; } = 10;
    public void GetDamageable(GameObject _hackTargetObject)
    {
        damageable = _hackTargetObject != null ? _hackTargetObject.GetComponent<IDamageable>() : null;
    }



    public override ToolTag thisToolTag { get; set; } = ToolTag.OverHeat;

    float damageTimer = 0;
    float damageTime = 1;


    GameObject effect;
    EnemyBase targetEnemy;

    protected override void Enter()
    {
        if (hackTargetObject == null)
        {
            EventEnd();
            return;
        }
        EventAdd(hackTargetObject);

        if (EffectManager.Instance != null)
        {
            effect = EffectManager.Instance.ActEffect_PositionTrace(EffectManager.EffectType.Fire, this.gameObject, Vector2.zero);
        }

        GetDamageable(hackTargetObject);
        targetEnemy = hackTargetObject.GetComponent<EnemyBase>();

        timer = setTime;
        damageTimer = damageTime;
    }

    protected override void Execute()
    {
        if (hackTargetObject == null || (targetEnemy != null && targetEnemy.isDead))
        {
            EventEnd();
            return;
        }

        // 稼働処理
        float dt = GameTimer.Instance.GetScaledDeltaTime();
        damageTimer -= dt;
        if (damageTimer <= 0)
        {
            if (damageable != null)
            {
                damageable.HackDmg(damage, 0);
            }
            damageTimer += damageTime;
        }
        Tracking(hackTargetObject);

        // 終了設定
        timer -= dt;
        if (timer <= 0 || (targetEnemy != null && targetEnemy.isDead))
        {
            EventEnd();
        }
    }

    protected override void Exit()
    {
        if (effect != null && effect.TryGetComponent<ParticleSystem>(out var ps))
        {
            ps.Stop();
        }
        EventRemove(hackTargetObject);
    }
}
