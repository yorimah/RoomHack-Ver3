using UnityEngine;

public class ToolEvent_Disruption : ToolEventBase, IToolEvent_Attack, IToolEvent_Target, IToolEvent_ToolManager
{

    public override ToolTag thisToolTag { get; set; } = ToolTag.Disruption;

    // IToolEvent_Attack
    public IDamageable damageable { get; set; }
    public int damage { get; set; } = 0;
    public void GetDamageable(GameObject _hackTargetObject)
    {
        damageable = _hackTargetObject != null ? _hackTargetObject.GetComponent<IDamageable>() : null;
    }


    // IToolEvent_Target
    public GameObject hackTargetObject { get; set; }
    public void Tracking(GameObject _gameObject)
    {
        if (_gameObject == null) return;
        this.transform.position = _gameObject.transform.position;
        this.transform.localEulerAngles = _gameObject.transform.localEulerAngles;
    }


    // IToolEvent_ToolManager
    public ToolManager toolManager { get; set; }
    public void GetToolManager()
    {
        toolManager = ToolManager.Instance;
    }


    protected override void Enter()
    {
        GetDamageable(hackTargetObject);
        GetToolManager();
    }

    protected override void Execute()
    {
        if (toolManager == null || toolManager.toolDataBank == null || toolManager.toolDataBank.toolDataList == null
            || hackTargetObject == null || damageable == null)
        {
            EventEnd();
            return;
        }

        // ハンドが0じゃなけりゃ起動
        var handData = toolManager.GetHandData();
        if (handData != null && handData.Count > 0)
        {
            if (EffectManager.Instance != null)
            {
                EffectManager.Instance.ActEffect(EffectManager.EffectType.HitDie, hackTargetObject.transform.position);
            }

            int rand = Random.Range(0, handData.Count);
            int toolIdx = (int)handData[rand];
            if (toolIdx >= 0 && toolIdx < toolManager.toolDataBank.toolDataList.Count)
            {
                int cost = toolManager.toolDataBank.toolDataList[toolIdx].toolCost;
                toolManager.HandTrash(rand);

                damage = cost * 10;
                damageable.HackDmg(damage, 0);
            }
            //EffectManager.Instance.ActEffect_Num(damage, hackTargetObject.transform.position, 1);
        }

        EventEnd();
    }

    protected override void Exit()
    {
    }
}
