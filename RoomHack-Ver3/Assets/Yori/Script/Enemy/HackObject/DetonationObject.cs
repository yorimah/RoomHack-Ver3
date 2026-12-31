using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
public class DetonationObject : BombCore, IHackObject, IDamageable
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

    void Start()
    {
        MaxHitPoint = serializeHitPoint;
        NowHitPoint = MaxHitPoint;
        HackObjectName = GetType().Name;
        armorInt = armorSerialze;
        MeshInit();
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
        _ = DieBomb();
    }

    protected override int GetBlastDamageLayer()
    {
        // 爆発ドラム缶は無差別（プレイヤー・敵・ドア・他ドラム缶すべてに命中）
        return 4;
    }

    public async UniTask DieBomb()
    {
        foreach (var col in GetComponents<Collider2D>())
        {
            col.enabled = false;
        }
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>())
        {
            sr.enabled = false;
        }
        await UniTask.Yield(cancellationToken: this.GetCancellationTokenOnDestroy());
        Bomb(() => gameObject.SetActive(false));
    }
}