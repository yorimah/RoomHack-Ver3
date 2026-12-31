using UnityEngine;
using Zenject;

public class Missile : BombCore, IDamageable
{
    [SerializeField, Header("爆発までの秒数")]
    private float explosionTimer = 3;

    [SerializeField, Header("最大HP")]
    private float serializeMaxHitPoint = 5f;

    public float MaxHitPoint { get; set; }

    public float NowHitPoint { get; set; }
    public int hitDamegeLayer { get; set; } = 4;

    public float hitStop { get; set; }
    // 汎用タイマー
    private float timer = 0;

    private SpriteRenderer spriteRen;
    private Color color;

    private float colorAlpha;

    private Rigidbody2D rb;

    [SerializeField, Header("ミサイル速度")]
    private float missileSpeed;

    private bool isFire;

    [SerializeField, Header("加速するまでの時間")]
    private float boostTime = 0.5f;

    private float boost;

    [SerializeField, Header("最初の減速")]
    private float deceleration;

    // エフェクト用
    GameObject effect;

    IPosition playerPosition;

    [Inject]
    public void Construct(float _hitStop, Vector2 shotDire, IPosition _position, Vector2 InitPos)
    {
        transform.up = shotDire;
        transform.position = InitPos + shotDire.normalized * 0.5f;
        playerPosition = _position;
        hitStop = _hitStop;
    }
    public void Start()
    {
        spriteRen = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (spriteRen != null)
        {
            color = spriteRen.color;
        }
        MeshInit();
        timer = 0;
        MaxHitPoint = serializeMaxHitPoint;
        NowHitPoint = MaxHitPoint;
        if (SeManager.Instance != null)
        {
            SeManager.Instance.Play("MissleMove");
        }

        // missileエフェクト用
        if (EffectManager.Instance != null)
        {
            effect = EffectManager.Instance.ActEffect_Trace(EffectManager.EffectType.MissileFire, this.gameObject,　Vector2.zero, -90);
        }
    }

    bool isExploded = false;

    private void FixedUpdate()
    {
        if (isExploded || isFire || rb == null)
        {
            return;
        }
        // 追尾移動
        MissileMove();
    }

    private void Update()
    {
        if (isExploded)
        {
            return;
        }

        // 爆発範囲表示
        if (isFire)
        {
            isExploded = true;
            if (SeManager.Instance != null)
            {
                SeManager.Instance.StopImmediately("MissleMove");
            }
            if (spriteRen != null) spriteRen.enabled = false;
            if (TryGetComponent<Collider2D>(out var col)) col.enabled = false;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            colorAlpha = 0;
            Bomb(() =>
            {
                if (meshObject != null) Destroy(meshObject);
                Destroy(gameObject);
            });
        }
        else
        {
            ExplosionRadius(explosionRadial);


            if (timer >= explosionTimer)
            {
                if (EffectManager.Instance != null)
                {
                    EffectManager.Instance.ActEffect(EffectManager.EffectType.Bomb, this.transform.position, 0, true);
                }
                isFire = true;
            }
            else
            {
                timer += GameTimer.Instance.GetScaledDeltaTime();
            }

            // 点滅処理
            if (spriteRen != null)
            {
                float progress = explosionTimer > 0f ? Mathf.Clamp01(timer / explosionTimer) : 1f;
                float freq = Mathf.Lerp(4f, 24f, progress);
                colorAlpha = 0.5f + 0.5f * Mathf.Sin(timer * freq);
                color.a = colorAlpha;
                spriteRen.color = color;
            }
        }
    }

    // 追尾中
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isExploded || isFire)
        {
            return;
        }
        if (collision.gameObject.TryGetComponent<IDamageable>(out var damage))
        {
            // 撃ったやつの種類以外に当たって爆発
            if (hitDamegeLayer != damage.hitDamegeLayer)
            {
                if (SeManager.Instance != null)
                {
                    SeManager.Instance.StopImmediately("MissleMove");
                }
                if (EffectManager.Instance != null)
                {
                    EffectManager.Instance.ActEffect(EffectManager.EffectType.Bomb, this.transform.position, 0, true);
                }
                isFire = true;
            }
        }
    }

    [Range(0f, 1f)]
    public float inertia = 0.9f;       // 慣性の強さ（大きいほど鈍い）

    private void MissileMove()
    {
        if (playerPosition == null || rb == null)
        {
            return;
        }

        // 最初は遅い
        if (timer <= boostTime)
        {
            boost = deceleration;
        }
        // 通常
        else
        {
            boost = 1;
        }
        // ターゲット方向
        Vector2 toTarget = ((Vector2)playerPosition.PlayerPosition - rb.position).normalized;

        // 現在の速度方向（正規化）
        Vector2 currentDir = rb.linearVelocity.sqrMagnitude > 0.0001f ? rb.linearVelocity.normalized : (Vector2)transform.up;
        // 過去のベクトルと新しいベクトルを合成（慣性あり）
        Vector2 blended = currentDir * inertia + toTarget * (1f - inertia);
        Vector2 blendedDir = blended.sqrMagnitude > 0.0001f ? blended.normalized : currentDir;

        // 速度を更新
        float timeScale = GameTimer.Instance != null ? GameTimer.Instance.GetCustomTimeScale() : 1f;
        rb.linearVelocity = blendedDir * missileSpeed * boost * timeScale;

        // 回転を進行方向に合わせる
        float angle = Mathf.Atan2(blendedDir.y, blendedDir.x) * Mathf.Rad2Deg - 90f;
        rb.MoveRotation(angle);

    }
    public void Die()
    {
        if (isExploded)
        {
            return;
        }
        isExploded = true;
        if (SeManager.Instance != null)
        {
            SeManager.Instance.StopImmediately("MissleMove");
        }
        if (effect != null)
        {
            effect.SetActive(false);
            effect = null;
        }
        Destroy(gameObject);
    }
    public void Explosion()
    {
        if (isExploded)
        {
            return;
        }
        isExploded = true;
        if (SeManager.Instance != null)
        {
            SeManager.Instance.StopImmediately("MissleMove");
        }
        if (spriteRen != null) spriteRen.enabled = false;
        if (TryGetComponent<Collider2D>(out var col)) col.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        colorAlpha = 0;
        Bomb(() =>
        {
            if (meshObject != null) Destroy(meshObject);
            Destroy(gameObject);
        });
    }
    public void HitDmg(int dmg, float hitStop)
    {
        if (isExploded) return;
        NowHitPoint -= dmg;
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
        if (isExploded) return;
        NowHitPoint -= dmg;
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
    public class Factory : PlaceholderFactory<float, Vector2, IPosition, Vector2, Missile>
    {

    }
}
