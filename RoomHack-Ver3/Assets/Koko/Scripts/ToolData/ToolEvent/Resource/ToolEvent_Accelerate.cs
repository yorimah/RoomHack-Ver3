using UnityEngine;

public class ToolEvent_Accelerate : ToolEventBase
{
    // 一時的廃止

    public override ToolTag thisToolTag { get; set; } = ToolTag.none;

    protected override void Enter()
    {
        if (ToolManager.Instance != null)
        {
            ToolManager.Instance.toolPlayAction -= AccelerateAction;
            ToolManager.Instance.toolPlayAction += AccelerateAction;
        }
    }

    protected override void Execute()
    {
        
    }

    protected override void Exit()
    {
        if (ToolManager.Instance != null)
        {
            ToolManager.Instance.toolPlayAction -= AccelerateAction;
        }
    }

    private void OnDestroy()
    {
        if (ToolManager.Instance != null)
        {
            ToolManager.Instance.toolPlayAction -= AccelerateAction;
        }
    }

    void AccelerateAction()
    {
        if (ToolManager.Instance != null)
        {
            ToolManager.Instance.ChangeRam(1);
        }
    }

}
