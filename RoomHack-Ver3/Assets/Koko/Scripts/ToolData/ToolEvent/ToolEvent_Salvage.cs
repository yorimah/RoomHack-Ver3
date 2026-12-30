using UnityEngine;

public class ToolEvent_Salvage : ToolEventBase, IToolEvent_ToolManager
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.Salvage;


    // IToolEvent_ToolManager
    public ToolManager toolManager { get; set; }
    public void GetToolManager()
    {
        toolManager = ToolManager.Instance;
    }


    protected override void Enter()
    {
        //EventAdd();

        GetToolManager();
    }

    protected override void Execute()
    {
        if (toolManager != null)
        {
            var trashData = toolManager.GetTrashData();
            if (trashData != null && trashData.Count > 0)
            {
                int rand = Random.Range(0, trashData.Count);
                toolManager.TrashToHand(rand);
            }
        }

        EventEnd();
    }

    protected override void Exit()
    {
        //EventRemove();
    }
}
