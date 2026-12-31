using UnityEngine;

public class ToolEvent_Armorust : ToolEventBase, IToolEvent_Target, IToolEvent_Time
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.Armorust;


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


    EnemyBase targetEnemy;
    Door targetDoor;
    DetonationObject targetDetonation;
    int startArmor;
    int disArmor = 20;

    GameObject effect;

    bool hasValidTarget;

    private int GetCurrentArmor()
    {
        if (targetEnemy != null) return targetEnemy.armorInt;
        if (targetDoor != null) return targetDoor.armorInt;
        if (targetDetonation != null) return targetDetonation.armorInt;
        return 0;
    }

    private void SetCurrentArmor(int value)
    {
        if (targetEnemy != null) targetEnemy.armorInt = value;
        else if (targetDoor != null) targetDoor.armorInt = value;
        else if (targetDetonation != null) targetDetonation.armorInt = value;
    }

    private bool HasLiveTarget()
    {
        if (targetEnemy != null) return true;
        if (targetDoor != null) return true;
        if (targetDetonation != null) return true;
        return false;
    }

    private bool IsTargetDead()
    {
        if (targetEnemy != null) return targetEnemy.isDead;
        if (targetDoor != null) return targetDoor.NowHitPoint <= 0f;
        if (targetDetonation != null) return targetDetonation.NowHitPoint <= 0f;
        return true;
    }

    protected override void Enter()
    {
        hasValidTarget = false;
        targetEnemy = null;
        targetDoor = null;
        targetDetonation = null;

        if (hackTargetObject == null)
        {
            EventEnd();
            return;
        }

        targetEnemy = hackTargetObject.GetComponent<EnemyBase>();
        if (targetEnemy == null)
        {
            targetDoor = hackTargetObject.GetComponent<Door>();
        }
        if (targetEnemy == null && targetDoor == null)
        {
            targetDetonation = hackTargetObject.GetComponent<DetonationObject>();
        }
        if (!HasLiveTarget())
        {
            EventEnd();
            return;
        }

        hasValidTarget = true;
        startArmor = GetCurrentArmor();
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
        if (EffectManager.Instance != null)
        {
            effect = EffectManager.Instance.ActEffect_PositionTrace(EffectManager.EffectType.Bad, this.gameObject, Vector2.zero);
        }
        timer = setTime;
    }

    protected override void Execute()
    {
        if (!hasValidTarget || !HasLiveTarget() || hackTargetObject == null)
        {
            EventEnd();
            return;
        }

        // 稼働処理
        SetCurrentArmor(Mathf.Max(0, startArmor - disArmor));
        Tracking(hackTargetObject);

        // 終了条件
        float dt = GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime;
        timer -= dt;
        if (timer <= 0 || IsTargetDead())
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
            if (!hasOtherActive && HasLiveTarget())
            {
                SetCurrentArmor(startArmor);
            }
        }
        EventRemove(hackTargetObject);
        if (effect != null && effect.TryGetComponent<ParticleSystem>(out var ps))
        {
            ps.Stop();
        }
        hasValidTarget = false;
        targetEnemy = null;
        targetDoor = null;
        targetDetonation = null;
    }
}
