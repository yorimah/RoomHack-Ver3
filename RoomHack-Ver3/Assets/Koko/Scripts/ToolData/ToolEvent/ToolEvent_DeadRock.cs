using UnityEngine;

public class ToolEvent_DeadRock : ToolEventBase, IToolEvent_Target, IToolEvent_Time
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.DeadRock;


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


    EnemyBase targetData;
    float startSpeed;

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
        startSpeed = targetData.moveCoefficient;
        if (hackTargetObject.TryGetComponent<IHackObject>(out var hackObj) && hackObj.nowHackEvent != null)
        {
            foreach (var ev in hackObj.nowHackEvent)
            {
                if (ev is ToolEvent_DeadRock existing && existing != this && existing.hasValidTarget)
                {
                    startSpeed = existing.startSpeed;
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
        targetData.moveCoefficient = 0;
        Tracking(hackTargetObject);

        // 終了条件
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
                    if (ev is ToolEvent_DeadRock other && other != this && other.isEventAct && other.hasValidTarget)
                    {
                        hasOtherActive = true;
                        break;
                    }
                }
            }
            if (!hasOtherActive && targetData != null)
            {
                targetData.moveCoefficient = startSpeed;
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
