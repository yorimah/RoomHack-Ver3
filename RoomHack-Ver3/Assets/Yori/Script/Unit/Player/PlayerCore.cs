using UnityEngine;
using Zenject;

public class PlayerCore : MonoBehaviour, IDamageable
{
    [SerializeField]
    Material material;

    [SerializeField]
    GameObject bulletPre;

    [Inject]
    IPlayerInput playerInput;

    [Inject]
    IPosition position;

    [Inject]
    ISetPlayerDied setPlayerDied;

    [Inject]
    IGetPlayerDie getPlayerDie;

    [Inject]
    IGetHitPoint getHitPoint;
    [Inject]
    ISetHitPoint setHitPoint;

    [Inject]
    IHaveGun haveGun;

    [Inject]
    IGetGunData gunData;

    [Inject]
    IGetMoveSpeed getMoveSpeed;

    PlayerStateContoller playerStateContoller;

    Rigidbody2D playerRigidBody;

    public float MaxHitPoint { get; private set; }
    public float NowHitPoint { get; set; }
    public int hitDamegeLayer { get; private set; } = 1;

    //　セッターや初期化はawakeで行うこと
    public void Awake()
    {
        playerRigidBody = GetComponent<Rigidbody2D>();
        if (getHitPoint != null)
        {
            MaxHitPoint = getHitPoint.MaxHitPoint;
            NowHitPoint = getHitPoint.NowHitPoint;
        }
    }

    public void Start()
    {
        playerStateContoller = new PlayerStateContoller(playerRigidBody, gunData, material, bulletPre,
           getMoveSpeed, gameObject, playerInput, haveGun);
        if (getPlayerDie != null)
        {
            getPlayerDie.PlayerDie += OnPlayerDied;
        }
    }

    public void Update()
    {
        position.PlayerPositionSet(transform);
    }

    private void OnPlayerDied()
    {
        playerStateContoller?.DieChangeState();
    }

    public void Die()
    {
        playerStateContoller?.DieChangeState();
        setPlayerDied?.DieSet();
    }

    private void OnDestroy()
    {
        if (getPlayerDie != null)
        {
            getPlayerDie.PlayerDie -= OnPlayerDied;
        }
        playerStateContoller?.Dispose();
    }

    public void HitDmg(int dmg, float hitStop)
    {
        setHitPoint?.DamageHitPoint(dmg);
        if (getHitPoint != null)
        {
            NowHitPoint = getHitPoint.NowHitPoint;
        }
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.ActEffect_Num(dmg, this.transform.position, 1);
        }

        if (getHitPoint != null && getHitPoint.NowHitPoint > 0)
        {
            if (hitDamegeLayer == 1 && SeManager.Instance != null)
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
        setHitPoint?.DamageHitPoint(dmg);
        if (getHitPoint != null)
        {
            NowHitPoint = getHitPoint.NowHitPoint;
        }
        if (getHitPoint != null && getHitPoint.NowHitPoint > 0)
        {
            if (hitDamegeLayer == 1 && SeManager.Instance != null)
            {
                SeManager.Instance.Play("Hit");
            }
            if (HitStopper.Instance != null)
            {
                HitStopper.Instance.StopTime(hitStop);
            }
        }
    }
}
