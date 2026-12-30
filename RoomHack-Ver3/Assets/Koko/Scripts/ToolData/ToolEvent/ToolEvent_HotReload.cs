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
        if (toolManager == null)
        {
            EventEnd();
            return;
        }

        var handData = toolManager.GetHandData();
        if (handData != null && handData.Count > 0 && toolManager.toolDataBank != null && toolManager.toolDataBank.toolDataList != null)
        {
            int lowestCost = int.MaxValue;
            int index = -1;
            for (int i = 0; i < handData.Count; i++)
            {
                int toolIdx = (int)handData[i];
                if (toolIdx >= 0 && toolIdx < toolManager.toolDataBank.toolDataList.Count)
                {
                    int nowCost = toolManager.toolDataBank.toolDataList[toolIdx].toolCost;
                    if (nowCost < lowestCost)
                    {
                        lowestCost = nowCost;
                        index = i;
                    }
                }
            }
            if (index >= 0)
            {
                toolManager.HandTrash(index);
            }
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
