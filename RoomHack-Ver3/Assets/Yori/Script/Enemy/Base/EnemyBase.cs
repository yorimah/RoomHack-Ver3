using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Zenject;
public enum EnemyStateType
{
    Idle,
    Move,
    Shot,
    Reload,
    Die,
    Clack,
    num
}
public class EnemyBase : MonoBehaviour, IDamageable, IHackObject
{
    // ハック関連
    public List<ToolType> cantHackToolType { get; set; } = new List<ToolType>();
    public List<ToolEventBase> nowHackEvent { get; set; } = new List<ToolEventBase>();

    public bool CanHack { get; set; } = false;

    public bool IsView { get; set; }

    // ダメージ関連
    public float MaxHitPoint { get; private set; } = 5;
    public float NowHitPoint { get; set; }
    public int hitDamegeLayer { get; set; } = 2;

    public IEnemyState currentState;

    [SerializeField, Header("動く速さ")]
    public float moveSpeed = 3f;

    [SerializeField, Header("障害物に使うレイヤー")]
    private LayerMask obstacleMask;

    // プレイヤーとの間に障害物があるか判別するスクリプト
    [System.NonSerialized]
    public PlayerCheck playerCheck;

    [SerializeField, Header("予備動作")]
    public float aimTime = 0.5f;


    public float moveCoefficient = 1;
    // GUNDATA
    [SerializeField, Header("GunData")]
    public GunData gunData;
    [HideInInspector]
    public int MAXBULLET;
    [HideInInspector]
    public int NOWBULLET;
    [HideInInspector]
    public int shotRate;
    [HideInInspector]
    public float bulletSpeed;
    [HideInInspector]
    public int stoppingPower;
    [HideInInspector]
    public float recoil;
    [HideInInspector]
    public float maxDiffusionRate = 15;
    [HideInInspector]
    public float minDiffusionRate = 1;

    [SerializeField, Header("弾")]
    public GameObject bulletObject;
    // 死亡フラグ
    public bool isDead = false;

    public float shotIntervalTime;

    [Inject]
    IPosition readOnlyPlayerPoision;

    [Inject]
    ISetEnemeyList setEnemeyList;

    public Vector3 PlayerPosition { get { return readOnlyPlayerPoision.PlayerPosition; } }

    public IPosition getIPosition { get { return readOnlyPlayerPoision; } }

    [Inject]
    ISetScoreDestroy setScoreDestroy;

    public string HackObjectName { get; protected set; }

    public int armorInt { get; set; }

    [SerializeField, Header("装甲")]
    private int armorSerialze = 0;

    [SerializeField, Header("MaxHP")]
    private int SerializeMaxHp;

    private float baseMoveSpeed;
    private bool baseMoveSpeedCaptured = false;

    public Rigidbody2D rigidbody;
    protected virtual void Awake()
    {
        if (!baseMoveSpeedCaptured)
        {
            baseMoveSpeed = moveSpeed;
            baseMoveSpeedCaptured = true;
        }
        GunDataInit();

        rigidbody = GetComponent<Rigidbody2D>();

        MaxHitPoint = SerializeMaxHp;
        if (MaxHitPoint <= 0)
        {
            MaxHitPoint = 5;
            Debug.Log("HP設定が0！ :" + gameObject.name);
        }
        NowHitPoint = MaxHitPoint;

        setEnemeyList?.EnemyListAdd(this);

        HackObjectName = GetType().Name;

        armorInt = armorSerialze;
    }

    protected EnemyStateType statetype;
    protected Dictionary<EnemyStateType, IEnemyState> states;

    public float diffusionRate;

    protected virtual void Update()
    {
        currentState?.Execute();
        float dt = GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime;
        if (rigidbody != null)
        {
            rigidbody.linearVelocity *= Mathf.Pow(Mathf.Max(0f, moveCoefficient), dt * 60f);
        }
        diffusionRate -= diffusionRate * Mathf.Clamp01(dt);
        diffusionRate = Mathf.Clamp(diffusionRate, minDiffusionRate, maxDiffusionRate);
    }

    public void ChangeState(EnemyStateType type)
    {
        if (states == null || !states.TryGetValue(type, out var nextState))
        {
            return;
        }
        if (isDead && type != EnemyStateType.Die)
        {
            return;
        }
        if (currentState == nextState)
        {
            return;
        }
        currentState?.Exit();
        currentState = nextState;
        statetype = type;
        currentState?.Enter();
    }

    public LayerMask GetObstacleMask()
    {
        return obstacleMask;
    }

    public void Die()
    {
        if (isDead)
        {
            return;
        }
        setScoreDestroy?.AddScoreDestroy(1);
        isDead = true;
        ChangeState(EnemyStateType.Die);
    }

    protected virtual void OnDestroy()
    {
        setEnemeyList?.EnemyListRemove(this);
    }

    public void GunDataInit()
    {
        if (!baseMoveSpeedCaptured)
        {
            baseMoveSpeed = moveSpeed;
            baseMoveSpeedCaptured = true;
        }
        if (gunData == null)
        {
            return;
        }
        shotRate = gunData.Rate;
        MAXBULLET = gunData.MaxBullet;
        NOWBULLET = MAXBULLET;
        bulletSpeed = gunData.BulletSpeed;
        stoppingPower = gunData.Power;
        shotIntervalTime = shotRate > 0 ? 1f / shotRate : 0f;
        moveSpeed = baseMoveSpeed + gunData.Maneuverability;
        recoil = gunData.Recoil;
    }
    public void HitDmg(int dmg, float hitStop)
    {
        if (isDead) return;
        // 防護点上回ってHP回復したわバカタレ
        int damage = dmg - armorInt;
        if (damage < 0) damage = 0;
        NowHitPoint -= damage;
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ActEffect_Num(damage, this.transform.position, 1);
            if (armorInt > 0)
            {
                EffectManager.Instance.ActEffect_Num(-armorInt, this.transform.position + Vector3.up * 0.2f, 1, new Color(0.8f, 0.8f, 0.8f, 1), 0.5f);
            }
        }

        if (NowHitPoint <= 0)
        {
            Die();
        }
        else
        {
            if (hitDamegeLayer == 2 && SeManager.Instance != null)
            {
                SeManager.Instance.Play("Hit");
            }
            if (HitStopper.Instance != null)
            {
                HitStopper.Instance.StopTime(hitStop);
            }
        }
    }

    public void HackDmg(int dmg, float hitStop)
    {
        if (isDead) return;
        // ハックダメージに防護点計算してたら意味ないやんけ！おい！
        NowHitPoint -= dmg;
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ActEffect_Num(dmg, this.transform.position, 1, new Color32(195, 4, 197, 255), 1);
        }

        if (NowHitPoint <= 0)
        {
            Die();
        }
        else
        {
            if (hitDamegeLayer == 2 && SeManager.Instance != null)
            {
                SeManager.Instance.Play("Hit");
            }
            if (HitStopper.Instance != null)
            {
                HitStopper.Instance.StopTime(hitStop);
            }
        }
    }


#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        // デバッグ用表示
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 14;
        Handles.Label(transform.position + Vector3.up * 1f, "HP " + NowHitPoint.ToString(), style);
        Handles.Label(transform.position + Vector3.up * 1.5f, "残弾 " + NOWBULLET.ToString(), style);
        if (currentState != null)
        {
            Handles.Label(transform.position + Vector3.up * 2f, "実行ステート " + currentState.ToString(), style);
        }
        Handles.Label(transform.position + Vector3.up * 2.5f, "CanHack " + CanHack.ToString(), style);
    }
#endif
}
