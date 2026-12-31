using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
public class BombCore : MonoBehaviour
{
    [SerializeField, Header("爆発半径")]
    public float explosionRadial = 3;
    [SerializeField, Header("爆発威力")]
    public int explosionPower;
    private int segment = 360;
    private Mesh mesh;
    protected GameObject meshObject;
    [SerializeField, Header("表示マテリアル")]
    private Material expRadialMaterial;

    [SerializeField]
    LayerMask targetLm;

    [SerializeField, Header("ExprosionPrefab")]
    private GameObject blastGameObject;

    private BombBlast bombBlast;

    private CircleCollider2D bomBlastCircleCollider;


    private CancellationTokenSource cancellationTokenSource;
    protected virtual int GetBlastDamageLayer()
    {
        return TryGetComponent<IDamageable>(out var selfDamageable) ? selfDamageable.hitDamegeLayer : 4;
    }

    public void Bomb(Action onComplete = null)
    {
        if (SeManager.Instance != null)
        {
            SeManager.Instance.Play("Explosion");
        }
        bombColliderRadial = 0f;
        bombBlast = Instantiate(blastGameObject, this.transform.position, Quaternion.identity).GetComponent<BombBlast>();
        if (bombBlast != null)
        {
            bombBlast.explosionPower = explosionPower;
            bombBlast.explosionRadial = explosionRadial;
            bombBlast.hitDamegeLayer = GetBlastDamageLayer();
            bomBlastCircleCollider = bombBlast.GetComponent<CircleCollider2D>();
            bombBlast.isExplosion = true;
        }

        cancellationTokenSource?.Cancel();
        cancellationTokenSource?.Dispose();
        cancellationTokenSource = new CancellationTokenSource();
        var linked = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationTokenSource.Token,
            this.GetCancellationTokenOnDestroy()
        );
        _ = Explasion(linked, onComplete);
    }
    float bombColliderRadial;

    public async UniTask Explasion(CancellationTokenSource linkedCts, Action onComplete = null)
    {
        var token = linkedCts.Token;
        try
        {
            while (bombColliderRadial < explosionRadial)
            {
                bombColliderRadial += 4 * (GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime);
                token.ThrowIfCancellationRequested();
                if (bomBlastCircleCollider != null)
                {
                    ExplosionRadius(bombColliderRadial);
                    bomBlastCircleCollider.radius = bombColliderRadial;
                }
                else
                {
                    break;
                }
                await UniTask.Yield(cancellationToken: token);
            }
            while (bombColliderRadial > 0)
            {
                bombColliderRadial -= 4 * (GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime);
                token.ThrowIfCancellationRequested();
                if (bomBlastCircleCollider != null)
                {
                    ExplosionRadius(Mathf.Max(0f, bombColliderRadial));
                    bomBlastCircleCollider.radius = Mathf.Max(0f, bombColliderRadial);
                }
                else
                {
                    break;
                }
                await UniTask.Yield(cancellationToken: token);
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (bombBlast != null)
            {
                bombBlast.gameObject.SetActive(false);
            }
            if (meshObject != null)
            {
                meshObject.SetActive(false);
            }
            linkedCts.Dispose();
            onComplete?.Invoke();
        }
    }
    private Vector3[] vertices;
    private int[] triangles;
    private Material runtimeMaterial;

    protected void MeshInit()
    {
        meshObject = new GameObject(gameObject.name + " ExplosionRadiusMesh");
        meshObject.AddComponent<MeshFilter>();
        var mr = meshObject.AddComponent<MeshRenderer>();
        runtimeMaterial = new Material(expRadialMaterial);
        runtimeMaterial.color = new Color(0.75f, 0, 0, 0.5f);
        mr.material = runtimeMaterial;
        mr.sortingOrder = -1;
        mesh = new Mesh();
        meshObject.GetComponent<MeshFilter>().mesh = mesh;
        vertices = new Vector3[segment + 2];
        triangles = new int[segment * 3];
    }

    protected virtual void OnDestroy()
    {
        cancellationTokenSource?.Cancel();
        cancellationTokenSource?.Dispose();
        cancellationTokenSource = null;
        if (mesh != null)
        {
            Destroy(mesh);
            mesh = null;
        }
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
            runtimeMaterial = null;
        }
        if (meshObject != null)
        {
            Destroy(meshObject);
            meshObject = null;
        }
    }

    protected void ExplosionRadius(float radius)
    {
        if (mesh == null)
        {
            return;
        }
        if (vertices == null || vertices.Length != segment + 2)
        {
            vertices = new Vector3[segment + 2];
        }
        if (triangles == null || triangles.Length != segment * 3)
        {
            triangles = new int[segment * 3];
        }

        mesh.Clear();

        // 中心は自分
        vertices[0] = transform.position;

        for (int i = 0; i < segment; i++)
        {
            float angle = (360f / segment) * i;
            float rad = angle * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0);

            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, radius, targetLm);
            if (hit.collider != null)
            {
                // 障害物に当たったらその地点を頂点にする
                vertices[i + 1] = hit.point;
            }
            else
            {
                // 何もなければ円周上の点
                vertices[i + 1] = transform.position + dir * radius;
            }

            // 三角形の設定
            if (i < segment - 1)
            {
                int start = i * 3;
                triangles[start] = 0;
                triangles[start + 1] = i + 2;
                triangles[start + 2] = i + 1;
            }
            else
            {
                // 最後は1番目の点とつなげる
                int start = i * 3;
                triangles[start] = 0;
                triangles[start + 1] = 1;
                triangles[start + 2] = i + 1;
            }
        }
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
