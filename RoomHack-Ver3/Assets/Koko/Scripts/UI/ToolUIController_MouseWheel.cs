using UnityEngine;
using System.Collections.Generic;

public class ToolUIController_MouseWheel : ToolUIController
{
    [SerializeField, Header("ToolTextDemoをあたっち")]
    GeneralUpdateText toolTextDemo;
    [SerializeField, Header("かりであたっち、きもすぎわろた")]
    ToolDataBank toolDataBank;

    private float scrollAccumulator = 0f;

    public override void SelectIndexCheck()
    {
        isHandOn = handToolUIList.Count > 0;

        if (!isHandOn)
        {
            selectIndex = 0;
            scrollAccumulator = 0f;
            return;
        }

        float delta = Input.mouseScrollDelta.y;
        if (!Mathf.Approximately(delta, 0f))
        {
            scrollAccumulator += delta;
            if (Mathf.Abs(scrollAccumulator) >= 0.5f)
            {
                int step = scrollAccumulator > 0f ? Mathf.CeilToInt(scrollAccumulator - 0.5f) : Mathf.FloorToInt(scrollAccumulator + 0.5f);
                if (step == 0)
                {
                    step = scrollAccumulator > 0f ? 1 : -1;
                }
                selectIndex -= step;
                if (Mathf.Abs(scrollAccumulator) >= 1f)
                {
                    scrollAccumulator -= step;
                }
                else
                {
                    scrollAccumulator = 0f;
                }
            }
        }

        if (selectIndex < 0) selectIndex = 0;
        if (selectIndex >= handToolUIList.Count) selectIndex = handToolUIList.Count - 1;

    }

    protected override void HandControl()
    {
        // ハンドのToolの位置と見た目
        // ハンドプレイ
        for (int i = 0; i < handToolUIList.Count; i++)
        {
            ToolUI hand = handToolUIList[i];

            // 初期設定
            Vector2 firstHandPos;
            firstHandPos.x = 0;
            //firstHandPos.y = ((handToolUIList.Count - 1) * -(handSpace / 2)) + handSpace * i;
            firstHandPos.y = -handSpace * (i - selectIndex) ;
            hand.toScale = handUIScale;
            hand.isTextDisp = false;
            hand.isBlackOut = true;

            bool hasCost = i < handCostList.Count && handCostList[i];
            bool canPlay = i < handPlayList.Count && handPlayList[i];

            // 選択中カードの説明文はコスト不足でも表示する
            if (i == selectIndex && toolTextDemo != null && toolDataBank != null
                && toolDataBank.TryGetToolData(hand.thisTool, out var toolData))
            {
                toolTextDemo.inputText = toolData.toolText;
            }

            // ツールコストが足りるかチェック
            if (!hasCost)
            {
                hand.isBlackOut = true;
            }
            else
            {
                if (canPlay)
                {
                    hand.isBlackOut = false;
                }

                // 情報出る、位置とサイズ移動
                if (i == selectIndex)
                {
                    firstHandPos.x -= 100;
                    hand.toScale = handUIScale * 1.2f;
                }
            }

            hand.toMovePosition = nowHandPos + firstHandPos;

            hand.isOpen = true;
        }
    }
}
