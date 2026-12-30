using UnityEngine;

public class ToolEvent_NullWorld : ToolEventBase, IToolEvent_Time, IToolEvent_ToolManager
{
    public override ToolTag thisToolTag { get; set; } = ToolTag.NullWorld;


    // IToolEvent_Time
    public float setTime { get; set; } = 3;
    public float timer { get; set; } = 0;


    // ToolManager
    public ToolManager toolManager { get; set; }
    public void GetToolManager()
    {
        toolManager = ToolManager.Instance;
    }


    private static ToolEvent_NullWorld activeInstance;
    private bool isPrimary = false;

    protected override void Enter()
    {
        GetToolManager();
        if (toolManager == null || toolManager.useableRam == null)
        {
            EventEnd();
            return;
        }

        if (activeInstance != null && activeInstance != this)
        {
            activeInstance.timer = activeInstance.setTime;
            isPrimary = false;
            EventEnd();
            return;
        }

        activeInstance = this;
        isPrimary = true;
        timer = setTime;

        // ramを0にする
        toolManager.ChangeRam(-toolManager.useableRam.RamNow);

        // 手札を全て捨てる
        int handNum = toolManager.GetHandData().Count;
        for (int i = 0; i < handNum; i++)
        {
            toolManager.HandTrash(0);
        }
    }

    protected override void Execute()
    {
        if (!isPrimary)
        {
            EventEnd();
            return;
        }
        // 終了条件
        timer -= GameTimer.Instance != null ? GameTimer.Instance.GetScaledDeltaTime() : Time.deltaTime;
        if (timer <= 0)
        {
            EventEnd();
        }
    }

    protected override void Exit()
    {
        if (!isPrimary)
        {
            return;
        }
        isPrimary = false;
        if (activeInstance == this)
        {
            activeInstance = null;
        }
        if (toolManager != null && toolManager.useableRam != null)
        {
            // Ramを全回復し、3ドロー
            toolManager.ChangeRam(toolManager.useableRam.RamCapacity);
            toolManager.DeckDraw();
            toolManager.DeckDraw();
            toolManager.DeckDraw();
        }
    }

    private void OnDestroy()
    {
        if (activeInstance == this)
        {
            activeInstance = null;
        }
    }
}
