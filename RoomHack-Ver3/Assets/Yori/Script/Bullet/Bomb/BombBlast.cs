using System.Collections.Generic;
using UnityEngine;

public class BombBlast : MonoBehaviour
{
    public float explosionRadial;
    public int explosionPower;
    public int hitDamegeLayer { get; set; } = 4;

    public bool isExplosion = false;

    private readonly HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();
    private ContactFilter2D wallFilter;

    private void Awake()
    {
        int wallMask = LayerMask.GetMask("Wall", "Wall_Window");
        if (wallMask == 0)
        {
            wallMask = 1 << 7;
        }
        wallFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = wallMask,
            useTriggers = false
        };
    }

    private void OnEnable()
    {
        hitTargets.Clear();
    }

    private readonly RaycastHit2D[] wallHitBuffer = new RaycastHit2D[4];

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isExplosion || collision == null)
        {
            return;
        }

        // IDamageable が取得できるか調べ、レイヤーと既ヒットを確認
        if (!collision.gameObject.TryGetComponent<IDamageable>(out var damage))
        {
            return;
        }
        if (hitDamegeLayer == damage.hitDamegeLayer || hitTargets.Contains(damage))
        {
            return;
        }

        Vector2 origin = transform.position;
        Vector2 targetPos = collision.transform.position;
        Vector2 dir = targetPos - origin;
        float dist = dir.magnitude;

        bool blockedByWall = false;
        if (dist > 0.001f)
        {
            int hitCount = Physics2D.Raycast(origin, dir / dist, wallFilter, wallHitBuffer, dist);
            for (int i = 0; i < hitCount; i++)
            {
                var hit = wallHitBuffer[i];
                // 対象自身（例: 爆風で破壊する Door）は遮蔽物扱いにしない
                if (hit.collider != null && hit.collider.gameObject != collision.gameObject)
                {
                    blockedByWall = true;
                    break;
                }
            }
        }

        if (!blockedByWall)
        {
            hitTargets.Add(damage);
            damage.HitDmg(explosionPower, 0);
        }
    }
}
