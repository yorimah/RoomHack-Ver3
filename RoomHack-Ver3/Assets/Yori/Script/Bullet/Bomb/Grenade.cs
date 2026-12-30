using UnityEngine;

public class Grenade : BombCore
{
    [SerializeField, Header("爆発までの秒数")]
    private float explosionTimer = 3;

    // 汎用タイマー
    private float timer = 0;

    private SpriteRenderer spriteRen;
    private Color color;

    private float colorAlpha;

    public float hitStop;

    private CircleCollider2D granadeCollider;
    bool isExplosion;

    bool isExploded = false;

    public void Start()
    {
        granadeCollider = GetComponent<CircleCollider2D>();
        spriteRen = GetComponent<SpriteRenderer>();
        color = spriteRen.color;
        granadeCollider.isTrigger = false;
        MeshInit();
        SeManager.Instance.Play("BomCount");
        isExplosion = false;
        isExploded = false;
    }

    private void Update()
    {
        if (isExploded)
        {
            return;
        }

        // 爆発範囲表示
        if (timer >= explosionTimer)
        {
            // 爆発（爆風完了後に破棄）
            isExploded = true;
            isExplosion = true;
            colorAlpha = 1;
            if (spriteRen != null) spriteRen.enabled = false;
            if (granadeCollider != null) granadeCollider.enabled = false;
            Bomb(() =>
            {
                if (meshObject != null) Destroy(meshObject);
                Destroy(gameObject);
            });
        }
        else
        {
            ExplosionRadius(explosionRadial);
            timer += GameTimer.Instance.GetScaledDeltaTime();
            colorAlpha = Mathf.Sin(Mathf.Pow(4, timer));
        }

        // 点滅        
        color.a = colorAlpha;
        spriteRen.color = color;
    }
}
