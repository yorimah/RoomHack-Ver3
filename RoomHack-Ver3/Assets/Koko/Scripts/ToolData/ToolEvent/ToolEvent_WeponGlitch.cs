using UnityEngine;

public class ToolEvent_WeponGlitch : ToolEventBase, IToolEvent_Target, IToolEvent_Time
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
    public float setTime { get; set; } = 3;
    public float timer { get; set; } = 0;


    public override ToolTag thisToolTag { get; set; } = ToolTag.WeponGlitch;

    EnemyBase targetData;
    float startInterval;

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
        startInterval = targetData.shotIntervalTime;
        if (hackTargetObject.TryGetComponent<IHackObject>(out var hackObj) && hackObj.nowHackEvent != null)
        {
            foreach (var ev in hackObj.nowHackEvent)
            {
                if (ev is ToolEvent_WeponGlitch existing && existing != this && existing.hasValidTarget)
                {
                    startInterval = existing.startInterval;
                    break;
                }
            }
        }

        EventAdd(hackTargetObject);
        if (EffectManager.Instance != null)
        {
            effect = EffectManager.Instance.ActEffect_PositionTrace(EffectManager.EffectType.Bad, this.gameObject, Vector2.zero);
        }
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
        targetData.shotIntervalTime = 9999;
        Tracking(hackTargetObject);

        // 終了設定
        if (GameTimer.Instance != null)
        {
            timer -= GameTimer.Instance.GetScaledDeltaTime();
        }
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
                    if (ev is ToolEvent_WeponGlitch other && other != this && other.isEventAct && other.hasValidTarget)
                    {
                        hasOtherActive = true;
                        break;
                    }
                }
            }
            if (!hasOtherActive && targetData != null)
            {
                targetData.shotIntervalTime = startInterval;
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
