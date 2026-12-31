using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
public class Door : MonoBehaviour, IDamageable, IHackObject
{
    public int armorInt { get; set; }

    [SerializeField, Header("装甲")]
    private int armorSerialze = 0;

    public string HackObjectName { get; protected set; }
    public List<ToolType> cantHackToolType { get; set; } = new List<ToolType>();
    public List<ToolEventBase> nowHackEvent { get; set; } = new List<ToolEventBase>();

    public bool CanHack { get; set; } = false;

    // ダメージ関連
    public float MaxHitPoint { get; private set; } = 5;
    public float NowHitPoint { get; set; }
    public int hitDamegeLayer { get; set; } = 2;

    [SerializeField, Header("ハックダメージ倍率")]
    private int hackMag = 10;

    [SerializeField, Header("HP")]
    private int serializeHitPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private BoxCollider2D boxCollider;

    // 長さ
    private float viewDistance = 1;
    // 分割数
    private int segment = 360;

    private float viewerAngle = 360;

    [SerializeField]
    LayerMask targetLayerMask;

    bool isHit;

    [SerializeField, Header("ドアのスプライト")]
    List<SpriteRenderer> spriteRendererList;

    [SerializeField]
    GameObject LeftDoor;

    [SerializeField]
    GameObject RightDoor;

    private Vector2 moveVec = new Vector2(1, 0);

    [SerializeField]
    Sprite deadSprite;

    [SerializeField]
    Sprite liveSprite;

    void Start()
    {
        MaxHitPoint = serializeHitPoint;
        NowHitPoint = MaxHitPoint;
        boxCollider = GetComponent<BoxCollider2D>();
        isHit = false;
        HackObjectName = GetType().Name;
        armorInt = armorSerialze;
    }

    private bool? lastCanHack = null;
    private readonly List<Collider2D> overlapBuffer = new List<Collider2D>(8);
    private ContactFilter2D enemyFilter;

    // Update is called once per frame
    void Update()
    {
        if (NowHitPoint > 0 && !isDead)
        {
            enemyFilter.useLayerMask = true;
            enemyFilter.layerMask = targetLayerMask;
            enemyFilter.useTriggers = Physics2D.queriesHitTriggers;
            overlapBuffer.Clear();
            int hitCount = Physics2D.OverlapCircle(transform.position, viewDistance, enemyFilter, overlapBuffer);
            isHit = false;
            for (int i = 0; i < hitCount; i++)
            {
                if (overlapBuffer[i] != null && overlapBuffer[i].TryGetComponent<EnemyBase>(out _))
                {
                    isHit = true;
                    break;
                }
            }
            // 何かしらあたってたら
            if (isHit)
            {
                OpenDoor(1);
            }
            else
            {
                CloseDoor();
            }
        }

        if (lastCanHack != CanHack)
        {
            lastCanHack = CanHack;
            string layerName = CanHack ? "playerView" : "Default";
            foreach (var spriteRenderer in spriteRendererList)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.sortingLayerName = layerName;
                }
            }
        }
    }


    Vector2 rightClamp = new Vector2(0.25f, 0.75f);
    Vector2 leftClamp = new Vector2(-0.75f, -0.25f);
    public void OpenDoor(int moveSpeed)
    {
        if (boxCollider != null) boxCollider.enabled = false;
        MoveDoor(LeftDoor, -moveSpeed, leftClamp);
        MoveDoor(RightDoor, moveSpeed, rightClamp);
    }

    public void MoveDoor(GameObject moveDoor, int moveDire, Vector2 clamp)
    {
        if (moveDoor == null) return;
        float dt = GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime;
        Vector2 moveTransform = moveDoor.transform.localPosition;
        moveTransform += moveDire * dt * this.moveVec;
        moveTransform.x = Mathf.Clamp(moveTransform.x, clamp.x, clamp.y);
        moveDoor.transform.localPosition = moveTransform;
    }

    public void CloseDoor()
    {
        if (boxCollider != null) boxCollider.enabled = true;
        MoveDoor(LeftDoor, 1, leftClamp);
        MoveDoor(RightDoor, -1, rightClamp);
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
        int totalDamage = dmg * hackMag;
        NowHitPoint -= totalDamage;
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ActEffect_Num(totalDamage, this.transform.position, 1, new Color32(195, 4, 197, 255), 1);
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
    private bool isDead = false;

    public void Die()
    {
        if (isDead)
        {
            return;
        }
        isDead = true;
        _ = DieOpenDoor();
    }
    public async UniTask DieOpenDoor()
    {
        var token = this.GetCancellationTokenOnDestroy();
        foreach (var spriteRender in spriteRendererList)
        {
            if (spriteRender != null && spriteRender.sprite == liveSprite)
            {
                spriteRender.sprite = deadSprite;
            }
        }
        try
        {
            while ((LeftDoor != null && LeftDoor.transform.localPosition.x > leftClamp.x)
                || (RightDoor != null && RightDoor.transform.localPosition.x < rightClamp.y))
            {
                OpenDoor(2);
                await UniTask.Yield(cancellationToken: token);
            }
        }
        catch (System.OperationCanceledException)
        {
            return;
        }

        if (boxCollider != null)
        {
            boxCollider.enabled = false;
        }
    }
}
