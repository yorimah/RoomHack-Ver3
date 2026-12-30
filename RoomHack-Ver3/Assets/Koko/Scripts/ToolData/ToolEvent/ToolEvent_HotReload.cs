using UnityEngine;

public class ToolEvent_HotReload : ToolEventBase, IToolEvent_ToolManager
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.HotReload;


    // IToolEvent_ToolManager
    public ToolManager toolManager { get; set; }
    public void GetToolManager()
    {
        toolManager = ToolManager.Instance;
    }


    protected override void Enter()
    {
        GetToolManager();
        //EventAdd();
    }


    protected override void Execute()
    {
        var handData = toolManager.GetHandData();
        if (handData.Count > 0)
        {
            int lowestCost = int.MaxValue;
            int index = 0;
            for (int i = 0; i < handData.Count; i++)
            {
                int nowCost = toolManager.toolDataBank.toolDataList[(int)handData[i]].toolCost;
                if (nowCost < lowestCost)
                {
                    lowestCost = nowCost;
                    index = i;
                }
            }
            toolManager.HandTrash(index);
        }

        toolManager.DeckDraw();
        toolManager.DeckDraw();

        EventEnd();
    }

    protected override void Exit()
    {
        //EventRemove();
    }



}
