using System.Collections.Generic;
using UnityEngine;

public class ViewerGenarater
{
    // 長さ
    private float viewDistance;
    // 外周円弧の分割数（角ベースの視界ポリゴンに加える補助レイ数）
    private int arcSegments;

    Mesh mesh;

    GameObject geneGameObject;

    LayerMask targetLayerMask;

    GameObject viewerObject;

    private const int DefaultHitBufferSize = 32;
    private const float RayAngleEpsilon = 0.00025f;
    private const float MinAngleDiff = 0.00001f;

    private readonly RaycastHit2D[] hackHitBuffer = new RaycastHit2D[DefaultHitBufferSize];
    private readonly List<Collider2D> overlapBuffer = new List<Collider2D>(32);
    private readonly List<Vector2> pathPointsBuffer = new List<Vector2>(64);
    private readonly List<float> rayAngles = new List<float>(512);
    private readonly List<float> uniqueAngles = new List<float>(512);
    private readonly List<Vector3> vertexList = new List<Vector3>(512);
    private readonly List<int> triangleList = new List<int>(1536);

    private readonly int wallLayer;
    private readonly ContactFilter2D hackContactFilter;
    private readonly ContactFilter2D wallOverlapFilter;

    private readonly List<IHackObject> preViewHackObjects = new List<IHackObject>();
    private readonly List<IHackObject> nowViewHackObjects = new List<IHackObject>();

    /// <summary>
    /// 生成する視界のプレハブ、生成するオブジェクト、壁として認識するレイヤー、外周分割数、半径。
    /// 壁コライダー（CompositeCollider2D / PolygonCollider2D / BoxCollider2D / EdgeCollider2D）の
    /// 頂点（角）＋微小オフセットにレイを飛ばすため、移動時も影の端が滑らかに壁の角へ吸着する。
    /// </summary>
    public ViewerGenarater(GameObject viewerPrefab, GameObject _geneGameObject, LayerMask _targetLayerMask,
        int _segment = 72, float _viewDistance = 20f)
    {
        geneGameObject = _geneGameObject;
        targetLayerMask = _targetLayerMask;
        arcSegments = Mathf.Clamp(_segment, 16, 96);
        viewDistance = _viewDistance;

        wallLayer = LayerMask.NameToLayer("Wall");
        if (wallLayer < 0)
        {
            wallLayer = 7;
        }
        hackContactFilter = new ContactFilter2D { useTriggers = Physics2D.queriesHitTriggers };
        wallOverlapFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = targetLayerMask,
            useTriggers = false
        };

        viewerObject = Object.Instantiate(viewerPrefab);
        viewerObject.gameObject.name = geneGameObject.name + ": Viewer";
        viewerObject.transform.localPosition = Vector2.zero;

        mesh = new Mesh();
        mesh.MarkDynamic();
        viewerObject.GetComponent<MeshFilter>().mesh = mesh;
    }

    public void ViewDestroy()
    {
        foreach (var prevHackObj in preViewHackObjects)
        {
            if (prevHackObj != null)
            {
                prevHackObj.CanHack = false;
            }
        }
        preViewHackObjects.Clear();
        nowViewHackObjects.Clear();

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

    /// <summary>
    /// 壁の角ベースの 2D Visibility Polygon で視界メッシュとハック可能判定を更新する。
    /// </summary>
    public void CircleViewerUpdate(Vector3 startRot, float viewerAngle = 360)
    {
        nowViewHackObjects.Clear();

        if (mesh == null || geneGameObject == null)
        {
            return;
        }

        Vector3 rawOrigin = geneGameObject.transform.position;
        Vector2 origin = new Vector2(rawOrigin.x, rawOrigin.y);

        Vector2 forward = new Vector2(startRot.x, startRot.y);
        if (forward.sqrMagnitude < 0.000001f)
        {
            forward = Vector2.up;
        }
        else
        {
            forward.Normalize();
        }

        float baseAngle = Mathf.Atan2(forward.y, forward.x);
        float baseAngleDeg = baseAngle * Mathf.Rad2Deg;
        float clampedDeg = Mathf.Clamp(viewerAngle, 1f, 360f);
        float halfAngleRad = clampedDeg * 0.5f * Mathf.Deg2Rad;
        bool isFullCircle = clampedDeg >= 359.99f;

        rayAngles.Clear();

        // 1. 外周を滑らかに保つための補助レイ（等間隔）
        if (isFullCircle)
        {
            float step = (Mathf.PI * 2f) / arcSegments;
            for (int i = 0; i < arcSegments; i++)
            {
                rayAngles.Add(-Mathf.PI + step * i);
            }
        }
        else
        {
            float step = (halfAngleRad * 2f) / arcSegments;
            for (int i = 0; i <= arcSegments; i++)
            {
                rayAngles.Add(-halfAngleRad + step * i);
            }
        }

        // 2. 視界内の壁コライダーの頂点（角）＋微小オフセット角度を追加
        float cornerQueryRadius = viewDistance + 1f;
        float cornerRangeSqr = cornerQueryRadius * cornerQueryRadius;
        overlapBuffer.Clear();
        Physics2D.OverlapCircle(origin, cornerQueryRadius, wallOverlapFilter, overlapBuffer);

        for (int c = 0; c < overlapBuffer.Count; c++)
        {
            Collider2D col = overlapBuffer[c];
            if (col == null)
            {
                continue;
            }
            CollectColliderCornerAngles(col, origin, cornerRangeSqr, baseAngleDeg, halfAngleRad, isFullCircle);
        }

        // 3. 角度順にソートして近接重複を除去
        rayAngles.Sort();
        uniqueAngles.Clear();
        for (int i = 0; i < rayAngles.Count; i++)
        {
            float a = rayAngles[i];
            if (uniqueAngles.Count == 0 || a - uniqueAngles[uniqueAngles.Count - 1] > MinAngleDiff)
            {
                uniqueAngles.Add(a);
            }
        }

        // 4. 各角度へレイキャストして頂点とハック可能オブジェクトを収集
        vertexList.Clear();
        vertexList.Add(new Vector3(origin.x, origin.y, 0f));

        int rayCount = uniqueAngles.Count;
        for (int i = 0; i < rayCount; i++)
        {
            float worldAngle = baseAngle + uniqueAngles[i];
            Vector2 dir = new Vector2(Mathf.Cos(worldAngle), Mathf.Sin(worldAngle));

            RaycastHit2D wallHit = Physics2D.Raycast(origin, dir, viewDistance, targetLayerMask);
            Vector2 endPoint;
            float hackRayDist;
            if (wallHit.collider != null)
            {
                endPoint = wallHit.point;
                hackRayDist = Mathf.Min(viewDistance, wallHit.distance + 0.05f);
            }
            else
            {
                endPoint = origin + dir * viewDistance;
                hackRayDist = viewDistance;
            }

            vertexList.Add(new Vector3(endPoint.x, endPoint.y, 0f));

            int hitCount = Physics2D.Raycast(origin, dir, hackContactFilter, hackHitBuffer, hackRayDist);
            for (int h = 0; h < hitCount; h++)
            {
                var hackHit = hackHitBuffer[h];
                if (hackHit.collider != null)
                {
                    if (hackHit.collider.gameObject.layer == wallLayer)
                    {
                        if (hackHit.collider.TryGetComponent<IHackObject>(out var wallInHackObject))
                        {
                            if (!nowViewHackObjects.Contains(wallInHackObject))
                            {
                                nowViewHackObjects.Add(wallInHackObject);
                                wallInHackObject.CanHack = true;
                            }
                        }
                        break;
                    }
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
        }

        // 前フレームに見えていて今フレームに見えないオブジェクトの CanHack を解除
        for (int i = 0; i < preViewHackObjects.Count; i++)
        {
            var prevHackObj = preViewHackObjects[i];
            if (prevHackObj != null && !nowViewHackObjects.Contains(prevHackObj))
            {
                prevHackObj.CanHack = false;
            }
        }
        preViewHackObjects.Clear();
        preViewHackObjects.AddRange(nowViewHackObjects);

        // 5. 三角形ファン構築（既存シェーダーと同じ巻き順 (0, i + 2, i + 1) を維持）
        triangleList.Clear();
        if (rayCount >= 2)
        {
            for (int i = 0; i < rayCount - 1; i++)
            {
                triangleList.Add(0);
                triangleList.Add(i + 2);
                triangleList.Add(i + 1);
            }
            if (isFullCircle && rayCount >= 3)
            {
                triangleList.Add(0);
                triangleList.Add(1);
                triangleList.Add(rayCount);
            }
        }

        mesh.Clear();
        mesh.SetVertices(vertexList);
        mesh.SetTriangles(triangleList, 0, true);
        mesh.RecalculateNormals();
    }

    private void CollectColliderCornerAngles(
        Collider2D col,
        Vector2 origin,
        float maxDistSqr,
        float baseAngleDeg,
        float halfAngleRad,
        bool isFullCircle)
    {
        Transform tr = col.transform;

        if (col is CompositeCollider2D composite)
        {
            int pathCount = composite.pathCount;
            for (int p = 0; p < pathCount; p++)
            {
                pathPointsBuffer.Clear();
                int count = composite.GetPath(p, pathPointsBuffer);
                for (int i = 0; i < count; i++)
                {
                    Vector3 worldPt = tr.TransformPoint(pathPointsBuffer[i]);
                    TryAddCornerAngle(worldPt, origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
                }
            }
        }
        else if (col is PolygonCollider2D poly)
        {
            int pathCount = poly.pathCount;
            for (int p = 0; p < pathCount; p++)
            {
                pathPointsBuffer.Clear();
                int count = poly.GetPath(p, pathPointsBuffer);
                for (int i = 0; i < count; i++)
                {
                    Vector3 worldPt = tr.TransformPoint(pathPointsBuffer[i]);
                    TryAddCornerAngle(worldPt, origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
                }
            }
        }
        else if (col is BoxCollider2D box)
        {
            Vector2 half = box.size * 0.5f;
            Vector2 offset = box.offset;
            TryAddCornerAngle(tr.TransformPoint(new Vector3(offset.x - half.x, offset.y - half.y, 0f)), origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
            TryAddCornerAngle(tr.TransformPoint(new Vector3(offset.x + half.x, offset.y - half.y, 0f)), origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
            TryAddCornerAngle(tr.TransformPoint(new Vector3(offset.x + half.x, offset.y + half.y, 0f)), origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
            TryAddCornerAngle(tr.TransformPoint(new Vector3(offset.x - half.x, offset.y + half.y, 0f)), origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
        }
        else if (col is EdgeCollider2D edge)
        {
            pathPointsBuffer.Clear();
            int count = edge.GetPoints(pathPointsBuffer);
            for (int i = 0; i < count; i++)
            {
                Vector3 worldPt = tr.TransformPoint(pathPointsBuffer[i]);
                TryAddCornerAngle(worldPt, origin, maxDistSqr, baseAngleDeg, halfAngleRad, isFullCircle);
            }
        }
    }

    private void TryAddCornerAngle(
        Vector3 worldPt,
        Vector2 origin,
        float maxDistSqr,
        float baseAngleDeg,
        float halfAngleRad,
        bool isFullCircle)
    {
        float dx = worldPt.x - origin.x;
        float dy = worldPt.y - origin.y;
        float distSqr = dx * dx + dy * dy;
        if (distSqr < 0.0001f || distSqr > maxDistSqr)
        {
            return;
        }

        float angleDeg = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
        float rel = Mathf.DeltaAngle(baseAngleDeg, angleDeg) * Mathf.Deg2Rad;

        if (!isFullCircle)
        {
            if (Mathf.Abs(rel) > halfAngleRad)
            {
                return;
            }
            float left = Mathf.Max(-halfAngleRad, rel - RayAngleEpsilon);
            float right = Mathf.Min(halfAngleRad, rel + RayAngleEpsilon);
            rayAngles.Add(left);
            rayAngles.Add(rel);
            rayAngles.Add(right);
        }
        else
        {
            rayAngles.Add(WrapAngleRad(rel - RayAngleEpsilon));
            rayAngles.Add(rel);
            rayAngles.Add(WrapAngleRad(rel + RayAngleEpsilon));
        }
    }

    private static float WrapAngleRad(float angle)
    {
        if (angle > Mathf.PI) return angle - Mathf.PI * 2f;
        if (angle <= -Mathf.PI) return angle + Mathf.PI * 2f;
        return angle;
    }
}
