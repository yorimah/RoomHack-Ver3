using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolEvent_Detonation : ToolEventBase, IToolEvent_Target/*, IToolEvent_Time*/
{
    // IToolEventBase_Target
    public GameObject hackTargetObject { get; set; }
    public void Tracking(GameObject _gameObject)
    {
        this.transform.position = _gameObject.transform.position;
        this.transform.localEulerAngles = _gameObject.transform.localEulerAngles;
    }

    //// IToolEvent_Time
    //public float setTime { get; set; } = 1;
    //public float timer { get; set; } = 0;


    public override ToolTag thisToolTag { get; set; } = ToolTag.Detonation;

    [SerializeField]
    GameObject granadePrefab;

    GameObject granade;

    protected override void Enter()
    {
        if (hackTargetObject == null || granadePrefab == null)
        {
            EventEnd();
            return;
        }
        Tracking(hackTargetObject);
        EventAdd(hackTargetObject);
        granade = Instantiate(granadePrefab, this.transform);
    }

    protected override void Execute()
    {
        if (granade == null || hackTargetObject == null)
        {
            EventEnd();
            return;
        }

        Tracking(hackTargetObject);
    }

    protected override void Exit()
    {
        if (granade != null)
        {
            Destroy(granade);
            granade = null;
        }
        EventRemove(hackTargetObject);
    }
}
