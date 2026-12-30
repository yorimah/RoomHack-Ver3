using System.Collections.Generic;
using UnityEngine;
using Zenject;
public class DeckDisp : MonoBehaviour
{
    [SerializeField, Header("要アタッチ")]
    ToolUI toolUIPrefab;

    public bool isDisp = false;

    [SerializeField, Header("toolDataBankアタッチ")]
    ToolDataBank toolDataBank;
    public List<ToolTag> inputToolList = new List<ToolTag>();

    List<ToolUI> toolUIList = new List<ToolUI>();
    List<RectTransform> toolUIRectList = new List<RectTransform>();

    public Vector2 startPos = Vector2.zero;
    public Vector2 basePos = Vector2.zero;
    public Vector2 spaceOffset = new Vector2(200, 300);
    public int horizonNum = 5;
    [Inject]
    IDeckList deckList;
    public void Start()
    {
        if (deckList != null && deckList.DeckList != null)
        {
            inputToolList = IntToDeck(deckList.DeckList);
        }
    }


    public List<ToolTag> IntToDeck(List<int> _list)
    {
        List<ToolTag> toolDeckList = new List<ToolTag>();
        if (_list == null || toolDataBank == null || toolDataBank.toolDataList == null)
        {
            return toolDeckList;
        }

        for (int i = 0; i < _list.Count; i++)
        {
            int idx = _list[i];
            if (idx >= 0 && idx < toolDataBank.toolDataList.Count)
            {
                toolDeckList.Add(toolDataBank.toolDataList[idx].toolTag);
            }
        }

        return toolDeckList;
    }
    private void Update()
    {

        if (isDisp)
        {
            //blind.SetActive(true);
            int cols = Mathf.Max(1, horizonNum);

            // プレハブ生成必要枚数以下なら
            while (inputToolList.Count > toolUIList.Count)
            {
                ToolUI ui = ToolUIGenerate(startPos);
                toolUIList.Add(ui);
                toolUIRectList.Add(ui.GetComponent<RectTransform>());
            }

            // ツールの表示設定
            for (int i = 0; i < toolUIList.Count; i++)
            {
                // inputListの数だけ表示
                if (i < inputToolList.Count)
                {
                    // ツール表示変更
                    if (!toolUIList[i].gameObject.activeSelf)
                    {
                        toolUIList[i].gameObject.SetActive(true);
                    }
                    toolUIList[i].thisTool = inputToolList[i];
                    toolUIList[i].isOpen = true;

                    // ツールのポジション計算
                    Vector2 pos = basePos;
                    pos.x =
                        basePos.x
                        - ((float)cols - 1) / 2 * spaceOffset.x
                        + i % cols * spaceOffset.x;
                    pos.y = basePos.y
                        + Mathf.Floor((inputToolList.Count - 1) / (float)cols) / 2 * spaceOffset.y
                        - Mathf.Floor(i / (float)cols) * spaceOffset.y;
                    // 位置決定
                    toolUIList[i].toMovePosition = pos;

                    // もしマウスカーソルが上にあるなら
                    if (toolUIList[i].isPointerOn)
                    {
                        // テキスト詳細表示
                        toolUIList[i].isTextDisp = true;
                        toolUIList[i].isBlackOut = true;
                        toolUIList[i].toScale = new Vector2(1.2f, 1.2f);
                        //Debug.Log(toolUIList[i].thisTool);
                    }
                    else
                    {
                        toolUIList[i].isTextDisp = false;
                        toolUIList[i].isBlackOut = false;
                        toolUIList[i].toScale = new Vector2(1.0f, 1.0f);
                    }
                }
                else
                {
                    // 非表示
                    if (toolUIList[i].gameObject.activeSelf)
                    {
                        toolUIList[i].gameObject.SetActive(false);
                    }
                    toolUIList[i].toMovePosition = startPos;
                }

            }
        }
        else
        {
            //blind.SetActive(false);

            for (int i = 0; i < toolUIList.Count; i++)
            {
                toolUIList[i].isOpen = false;
                toolUIList[i].toMovePosition = startPos;

                toolUIList[i].isTextDisp = false;
                toolUIList[i].isBlackOut = false;
                toolUIList[i].toScale = new Vector2(1.0f, 1.0f);

                // 目標地点に到達
                if (toolUIList[i].gameObject.activeSelf
                    && toolUIRectList[i] != null
                    && Vector2.Distance(toolUIRectList[i].localPosition, startPos) < 10 /*&& !toolUIList[i].isMove*/)
                {
                    // 表示を消す
                    toolUIList[i].gameObject.SetActive(false);
                }
            }
        }
    }
    public void DeckDispButton()
    {
        isDisp = !isDisp;
    }
    ToolUI ToolUIGenerate(Vector2 _pos)
    {
        ToolUI instance = Instantiate(toolUIPrefab, _pos, Quaternion.identity, this.transform);
        instance.GetComponent<RectTransform>().localPosition = _pos;
        instance.gameObject.SetActive(false);
        instance.isMovePointable = false;
        return instance;
    }
}
