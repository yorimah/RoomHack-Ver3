using System.Collections.Generic;
using UnityEngine;

public class ViewerGenarater
{
    // 長さ
    private float viewDistance;
    // 分割数
    private int segment;

    Mesh mesh;

    GameObject geneGameObject;

    LayerMask targetLayerMask;

    GameObject viewerObject;

    Vector3[] vertices;
    int[] triangles;

    private const int DefaultHitBufferSize = 32;
    private readonly RaycastHit2D[] hackHitBuffer = new RaycastHit2D[DefaultHitBufferSize];
    private readonly int wallLayer;
    private readonly ContactFilter2D hackContactFilter;

    /// <summary>
    /// 生成する視界のプレハブ、生成するオブジェクト、壁として認識するレイヤー、円の分割数、半径。
    /// 表示する視界一つにつき一つ生成すること
    /// </summary>
    /// <param name="viewerPrefab"></param>
    /// <param name="_geneGameObject"></param>
    /// <param name="_targetLayerMask"></param>
    /// <param name="_segment"></param>
    /// <param name="_viewDistance"></param>
    public ViewerGenarater(GameObject viewerPrefab, GameObject _geneGameObject, LayerMask _targetLayerMask,
        int _segment = 180, float _viewDistance = 20f)
    {
        geneGameObject = _geneGameObject;

        targetLayerMask = _targetLayerMask;

        segment = Mathf.Max(3, _segment);

        viewDistance = _viewDistance;

        wallLayer = LayerMask.NameToLayer("Wall");
        if (wallLayer < 0)
        {
            wallLayer = 7;
        }
        hackContactFilter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers };

        viewerObject = Object.Instantiate(viewerPrefab);
        viewerObject.gameObject.name = geneGameObject.name + ": Viewer";
        viewerObject.transform.localPosition = Vector2.zero;

        mesh = new Mesh();
        viewerObject.GetComponent<MeshFilter>().mesh = mesh;

        vertices = new Vector3[segment + 2];
        triangles = new int[segment * 3];
    }

    public void ViewDestroy()
    {
        if (mesh != null)
        {
            mesh.Clear();
            Object.Destroy(mesh);
            mesh = null;
        }
        if (viewerObject != null)
        {
            Object.Destroy(viewerObject);
            viewerObject = null;
        }
    }

    List<IHackObject> preViewHackObjects = new List<IHackObject>();
    List<IHackObject> nowViewHackObjects = new List<IHackObject>();

    /// <summary>
    /// 初期は円の視界を生成。
    /// </summary>
    /// <param name="viewerAngle"></param>
    public void CircleViewerUpdate(Vector3 startRot, float viewerAngle = 360)
    {
        nowViewHackObjects.Clear();

        if (mesh != null && geneGameObject != null)
        {
            mesh.Clear();

            Vector3 origin = geneGameObject.transform.position;
            // 中心は生成するオブジェクト
            vertices[0] = origin;
            float halhAngle = viewerAngle * 0.5f;

            for (int i = 0; i <= segment; i++)
            {
                float diffusionAngle = -halhAngle + (viewerAngle / segment) * i;

                Quaternion rot = Quaternion.AngleAxis(diffusionAngle, Vector3.forward);
                Vector3 dir = rot * startRot;

                RaycastHit2D wallHit = Physics2D.Raycast(origin, dir, viewDistance, targetLayerMask);

                if (wallHit.collider != null)
                {
                    // 障害物に当たったらその地点を頂点にする
                    vertices[i + 1] = wallHit.point;
                }
                else
                {
                    // 何もなければ円周上の点
                    vertices[i + 1] = origin + dir * viewDistance;
                }

                int hitCount = Physics2D.Raycast(origin, dir, hackContactFilter, hackHitBuffer, viewDistance);
                for (int h = 0; h < hitCount; h++)
                {
                    var hackHit = hackHitBuffer[h];
                    if (hackHit.collider != null)
                    {
                        if (hackHit.collider.gameObject.layer == wallLayer)
                        {
                            if (hackHit.collider.TryGetComponent<IHackObject>(out var wallInhackObject))
                            {
                                if (!nowViewHackObjects.Contains(wallInhackObject))
                                {
                                    nowViewHackObjects.Add(wallInhackObject);
                                    wallInhackObject.CanHack = true;
                                }
                            }
                            break;
                        }
                        // 見つけたリストに入ってなかったら見つけたリストぶち込む
                        if (hackHit.collider.TryGetComponent<IHackObject>(out var hackObject))
                        {
                            if (!nowViewHackObjects.Contains(hackObject))
                            {
                                nowViewHackObjects.Add(hackObject);
                                hackObject.CanHack = true;
                            }
                        }
                    }
                }

                if (i < segment)
                {
                    int start = i * 3;
                    // 中心
                    triangles[start] = 0;
                    // 左上
                    triangles[start + 1] = i + 2;
                    // 右上
                    triangles[start + 2] = i + 1;
                }
            }

            // 今見つけたやつと前フレームで見つけたやつを見て、なかったらCanHackをfalseにする。
            foreach (var prevHackObj in preViewHackObjects)
            {
                if (!nowViewHackObjects.Contains(prevHackObj))
                {
                    prevHackObj.CanHack = false;
                }
            }
            preViewHackObjects.Clear();
            preViewHackObjects.AddRange(nowViewHackObjects);

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
        }
    }
}
