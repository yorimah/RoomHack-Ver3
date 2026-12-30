using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectWallCheck
{
    // 2点間にwallを持つものがないかをboolで返答
    public RaycastHit2D WallHit(Transform _from, Transform _for, LayerMask _layerMask)
    {
        Vector2 dir = _for.position - _from.position;
        float dist = dir.magnitude;
        RaycastHit2D hit = Physics2D.Raycast(_from.position, dir, dist, _layerMask);
        Debug.DrawRay(_from.position, dir);

        return hit;
    }


}
