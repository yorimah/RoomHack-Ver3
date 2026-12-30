using UnityEngine;

public class ToolEvent_Armorust : ToolEventBase, IToolEvent_Target, IToolEvent_Time
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.Armorust;


    // IToolEventBase_Target
    public GameObject hackTargetObject { get; set; }
    public void Tracking(GameObject _gameObject)
    {
        this.transform.position = _gameObject.transform.position;
        this.transform.localEulerAngles = _gameObject.transform.localEulerAngles;
    }

    // IToolEvent_Time
    public float setTime { get; set; } = 3;
    public float timer { get; set; } = 0;


    EnemyBase targetData;
    int startArmor;
    int disArmor = 20;

    GameObject effect;

    bool hasValidTarget;

    protected override void Enter()
    {
        hasValidTarget = false;
        if (hackTargetObject == null)
        {
            EventEnd();
            return;
        }

        targetData = hackTargetObject.GetComponent<EnemyBase>();
        if (targetData == null)
        {
            EventEnd();
            return;
        }

        hasValidTarget = true;
        startArmor = targetData.armorInt;
        if (hackTargetObject.TryGetComponent<IHackObject>(out var hackObj) && hackObj.nowHackEvent != null)
        {
            foreach (var ev in hackObj.nowHackEvent)
            {
                if (ev is ToolEvent_Armorust existing && existing != this && existing.hasValidTarget)
                {
                    startArmor = existing.startArmor;
                    break;
                }
            }
        }

        EventAdd(hackTargetObject);
        effect = EffectManager.Instance.ActEffect_PositionTrace(EffectManager.EffectType.Bad, this.gameObject, Vector2.zero);
        timer = setTime;
    }

    protected override void Execute()
    {
        if (!hasValidTarget || targetData == null || hackTargetObject == null)
        {
            EventEnd();
            return;
        }

        // 稼働処理
        targetData.armorInt = Mathf.Max(0, startArmor - disArmor);
        Tracking(hackTargetObject);

        // 終了条件
        timer -= GameTimer.Instance.GetScaledDeltaTime();
        if (timer <= 0 || targetData.isDead)
        {
            EventEnd();
        }
    }

    protected override void Exit()
    {
        if (hasValidTarget)
        {
            bool hasOtherActive = false;
            if (hackTargetObject != null && hackTargetObject.TryGetComponent<IHackObject>(out var hackObj) && hackObj.nowHackEvent != null)
            {
                foreach (var ev in hackObj.nowHackEvent)
                {
                    if (ev is ToolEvent_Armorust other && other != this && other.isEventAct && other.hasValidTarget)
                    {
                        hasOtherActive = true;
                        break;
                    }
                }
            }
            if (!hasOtherActive && targetData != null)
            {
                targetData.armorInt = startArmor;
            }
        }
        EventRemove(hackTargetObject);
        if (effect != null && effect.TryGetComponent<ParticleSystem>(out var ps))
        {
            ps.Stop();
        }
        hasValidTarget = false;
    }
}
