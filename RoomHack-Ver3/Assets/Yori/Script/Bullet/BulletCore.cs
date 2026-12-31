using UnityEngine;

public class BulletCore : MonoBehaviour, IDamageable
{
    public float MaxHitPoint { get; set; }

    public float NowHitPoint { get; set; }

    public int hitDamegeLayer { get; set; }

    public int stoppingPower;

    public float hitStopTime;

    private Rigidbody2D rb;

    private Vector2 initVel;
    [SerializeField] private float lifeTime = 10f;
    private float elapsedLifeTime = 0f;
    private bool isHit = false;

    public void Start()
    {
        rb = this.GetComponent<Rigidbody2D>();
        MaxHitPoint = 1;
        NowHitPoint = MaxHitPoint;

        initVel = rb.linearVelocity;

        if (SeManager.Instance != null)
        {
            SeManager.Instance.Play("9mm");
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
    
    private void FixedUpdate()
    {
        float timeScale = GameTimer.Instance != null ? GameTimer.Instance.GetCustomTimeScale() : 1f;
        elapsedLifeTime += Time.fixedDeltaTime * timeScale;
        if (elapsedLifeTime >= lifeTime)
        {
            Die();
            return;
        }
        if (rb == null)
        {
            return;
        }
        // GameTimer のカスタムタイムスケール・playTime に完全連動
        rb.linearVelocity = initVel * timeScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isHit || collision.gameObject.TryGetComponent<BulletCore>(out var bullet))
        {
            return;
        }
        // IDamegebableが与えられるか調べる。与えられるならdmglayerを調べて当たるか判断
        if (collision.gameObject.TryGetComponent<IDamageable>(out var damage))
        {
            if (this.hitDamegeLayer != damage.hitDamegeLayer)
            {
                isHit = true;
                // 壁以外ならヒットエフェクト
                if (damage.hitDamegeLayer != 3)
                {
                    EffectManager.Instance.ActEffect(EffectManager.EffectType.HitDamage, this.transform.position, (this.transform.localEulerAngles.z + 90), true);
                }
                else
                {
                    EffectManager.Instance.ActEffect(EffectManager.EffectType.HitWall, this.transform.position, (this.transform.localEulerAngles.z + 90), true);
                }

                damage.HitDmg(stoppingPower, hitStopTime);
                Die();
            }
        }
    }

    public void HackDmg(int dmg, float hitStop)
    {
        NowHitPoint -= dmg;
        if (NowHitPoint <= 0)
        {
            Die();
        }
        else
        {
            if (hitDamegeLayer == 2)
            {
                SeManager.Instance.Play("Hit");
            }
            HitStopper.Instance.StopTime(hitStop);
        }
    }
    public void HitDmg(int dmg, float hitStop)
    {
        NowHitPoint -= dmg;
        if (NowHitPoint <= 0)
        {
            Die();
        }
        else
        {
            if (hitDamegeLayer == 2)
            {
                SeManager.Instance.Play("Hit");
            }
            HitStopper.Instance.StopTime(hitStop);
        }
    }
}
