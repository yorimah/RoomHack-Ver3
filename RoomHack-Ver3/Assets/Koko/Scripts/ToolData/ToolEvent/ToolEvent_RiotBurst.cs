using UnityEngine;

public class ToolEvent_RiotBurst : ToolEventBase, IToolEvent_Attack, IToolEvent_Target, IToolEvent_ToolManager
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.RiotBurst;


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


    // ToolManager
    public ToolManager toolManager { get; set; }
    public void GetToolManager()
    {
        toolManager = ToolManager.Instance;
    }


    protected override void Enter()
    {
        GetDamageable(hackTargetObject);
        GetToolManager();

        if (EffectManager.Instance != null && hackTargetObject != null)
        {
            EffectManager.Instance.ActEffect(EffectManager.EffectType.HitDie, hackTargetObject.transform.position);
        }

        //EventAdd();
    }

    protected override void Execute()
    {
        if (toolManager != null && damageable != null && hackTargetObject != null)
        {
            var trashData = toolManager.GetTrashData();
            damage = (trashData != null ? trashData.Count : 0) * 10;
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
