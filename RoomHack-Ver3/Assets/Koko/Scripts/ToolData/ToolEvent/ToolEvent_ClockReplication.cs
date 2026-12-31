using UnityEngine;
using System.Collections.Generic;

public class ToolEvent_ClockReplication : ToolEventBase, IToolEvent_Target
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.ClockReplication;


    // IToolEventBase_Target
    public GameObject hackTargetObject { get; set; }
    public void Tracking(GameObject _gameObject)
    {
        this.transform.position = _gameObject.transform.position;
        this.transform.localEulerAngles = _gameObject.transform.localEulerAngles;
    }

    List<ToolEventBase> nowEvent;

    protected override void Enter()
    {
        if (hackTargetObject == null)
        {
            EventEnd();
            return;
        }
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ActEffect(EffectManager.EffectType.HitDie, hackTargetObject.transform.position);
        }

        //EventAdd();
    }

    private const float MaxTimerDuration = 60f;

    protected override void Execute()
    {
        if (hackTargetObject != null && hackTargetObject.TryGetComponent<IHackObject>(out var hackObj) && hackObj.nowHackEvent != null)
        {
            // 対象についてるHackEventを取得
            nowEvent = hackObj.nowHackEvent;

            // HackEvent内のIToolEvent_Timeを検知し、そのtimerを2倍にする（上限あり）
            for (int i = 0; i < nowEvent.Count; i++)
            {
                if (nowEvent[i] != null && nowEvent[i].TryGetComponent<IToolEvent_Time>(out var timeEvent))
                {
                    timeEvent.timer = Mathf.Min(timeEvent.timer * 2f, MaxTimerDuration);
                }
            }
        }

        EventEnd();
    }

    protected override void Exit()
    {
        //EventRemove();
    }


}
