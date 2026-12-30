using System;
using UnityEngine;

public class SparkEffect : MonoBehaviour
{
    public bool isAct = false;
    bool lateAct = false;

    public Vector2 startPos;
    public Vector2 endPos;

    [SerializeField]
    GameObject[] sparkList;

    [SerializeField]
    GameObject layerObject;

    private void Update()
    {
        if (isAct)
        {
            if (!lateAct)
            {
                this.transform.position = startPos;
                Vector2 dir = endPos - startPos;
                if (dir.sqrMagnitude > Mathf.Epsilon)
                {
                    this.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
                }

                lateAct = true;
            }

            for (int i = 0; i < sparkList.Length; i++)
            {

            }





        }
    }
}
