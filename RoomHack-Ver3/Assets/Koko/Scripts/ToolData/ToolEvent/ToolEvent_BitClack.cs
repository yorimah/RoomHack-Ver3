using UnityEngine;

public class ToolEvent_BitClack : ToolEventBase, IToolEvent_Attack, IToolEvent_Target
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.BitCrack;


    // IToolEvent_Attack
    public IDamageable damageable { get; set; }
    public int damage { get; set; } = 10;
    public void GetDamageable(GameObject _hackTargetObject)
    {
        damageable = _hackTargetObject != null ? _hackTargetObject.GetComponent<IDamageable>() : null;
    }

    // IToolEventBase_Target
    public GameObject hackTargetObject { get; set; }
    public void Tracking(GameObject _gameObject)
    {
        if (_gameObject == null) return;
        this.transform.position = _gameObject.transform.position;
        this.transform.localEulerAngles = _gameObject.transform.localEulerAngles;
    }


    protected override void Enter()
    {
        if (hackTargetObject == null)
        {
            EventEnd();
            return;
        }
        GetDamageable(hackTargetObject);

        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ActEffect(EffectManager.EffectType.HitDie, hackTargetObject.transform.position);
        }

        //EventAdd();
    }

    protected override void Execute()
    {
        if (damageable != null && hackTargetObject != null)
        {
            damageable.HackDmg(damage, 0);
        }
        //EffectManager.Instance.ActEffect_Num(damage, hackTargetObject.transform.position, 1);

        EventEnd();
    }

    protected override void Exit()
    {
        //EventRemove();
    }
}
