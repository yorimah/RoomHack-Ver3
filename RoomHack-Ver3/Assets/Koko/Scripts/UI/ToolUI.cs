using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ToolUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField, Header("仮でアタッチするンゴ、どっかにまとめときてえな")]
    ToolDataBank toolDataBank;

    [SerializeField, Header("ツール枠アタッチ")]
    List<Sprite> toolFlameList = new List<Sprite>();

    public ToolTag thisTool;

    RectTransform flameRect;

    // 表裏系変数
    public bool isOpen = false;
    float reverseNum = -1;
    Image flameImage;

    // アイコン変数
    [SerializeField, Header("アイコンオブジェクトをアタッチ")]
    GameObject toolIcon;
    Image iconImage;


    // 移動変数
    public Vector2 toMovePosition;
    public bool isMove;         // 移動中か否か
    float moveSpeed = 1.0f;     // 移動速度

    // サイズ変数
    public Vector2 toScale = new Vector2(1, 1);
    float scaleSpeed = 1.0f;     // サイズ変更速度

    // マウスポインターがのってるか否か
    public bool isPointerOn = false;
    // 移動中でもマウス反応するか
    public bool isMovePointable = true;


    // テキストUIアタッチ
    [SerializeField]Text nameText;
    [SerializeField]Text costText;
    [SerializeField]GeneralUpdateText effectText;

    [SerializeField] GameObject blackScreen;

    // 効果表示変数
    bool isNameCostDisp = false;
    public bool isTextDisp = false;
    public bool isBlackOut = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 動いてない時だけ機能するように変更
        if (!isMove || isMovePointable)
        {
            SeManager.Instance.Play("toolMove");
            isPointerOn = true;
        }
    }



    public void OnPointerExit(PointerEventData eventData)
    {
        SeManager.Instance.StopImmediately("toolMove");
        isPointerOn = false;
    }

    private void Start()
    {
        flameImage = GetComponent<Image>();
        flameRect = GetComponent<RectTransform>();

        iconImage = toolIcon.GetComponent<Image>();
    }

    private void Update()
    {
        ReverseProcess();

        ToolDisp();

        MoveProcess();

        ScaleProcess();


        nameText.gameObject.SetActive(isNameCostDisp);
        costText.gameObject.SetActive(isNameCostDisp);
        toolIcon.gameObject.SetActive(isNameCostDisp);
    }

    ToolTag lastDisplayedTool = (ToolTag)(-1);
    bool lastWasFront = false;

    void ReverseProcess()
    {
        if (isOpen)
        {
            reverseNum = 1;
        }
        else
        {
            reverseNum = -1;
        }

        if (toolDataBank == null || toolDataBank.toolDataList == null)
        {
            return;
        }

        if (flameRect.localScale.x >= 0)
        {
            isNameCostDisp = true;
            if (!lastWasFront || lastDisplayedTool != thisTool)
            {
                int toolIdx = (int)thisTool;
                if (toolIdx >= 0 && toolIdx < toolDataBank.toolDataList.Count)
                {
                    var data = toolDataBank.toolDataList[toolIdx];
                    int frameIdx = (int)data.toolType;
                    if (flameImage != null && frameIdx >= 0 && frameIdx < toolFlameList.Count)
                    {
                        flameImage.sprite = toolFlameList[frameIdx];
                    }
                    if (iconImage != null) iconImage.sprite = data.toolIconSprite;
                    if (nameText != null) nameText.text = data.toolName;
                    if (costText != null) costText.text = data.toolCost.ToString();
                }
                lastDisplayedTool = thisTool;
                lastWasFront = true;
            }
        }
        else
        {
            isNameCostDisp = false;
            if (lastWasFront || lastDisplayedTool == (ToolTag)(-1))
            {
                int noneIdx = (int)ToolTag.none;
                if (flameImage != null && noneIdx >= 0 && noneIdx < toolDataBank.toolDataList.Count)
                {
                    int frameIdx = (int)toolDataBank.toolDataList[noneIdx].toolType;
                    if (frameIdx >= 0 && frameIdx < toolFlameList.Count)
                    {
                        flameImage.sprite = toolFlameList[frameIdx];
                    }
                }
                lastWasFront = false;
                lastDisplayedTool = ToolTag.none;
            }
        }
    }

    void ToolDisp()
    {
        if (isTextDisp)
        {
            effectText.gameObject.SetActive(true);
            int toolIdx = (int)thisTool;
            if (toolDataBank != null && toolDataBank.toolDataList != null && toolIdx >= 0 && toolIdx < toolDataBank.toolDataList.Count)
            {
                effectText.inputText = toolDataBank.toolDataList[toolIdx].toolText;
            }
        }
        else
        {
            effectText.gameObject.SetActive(false);
        }

        Color targetColor = isBlackOut ? new Color(1, 1, 1, 0.5f) : new Color(1, 1, 1, 1f);
        if (flameImage != null && flameImage.color != targetColor)
        {
            flameImage.color = targetColor;
        }
        if (iconImage != null && iconImage.color != targetColor)
        {
            iconImage.color = targetColor;
        }
        if (blackScreen != null && blackScreen.activeSelf != isBlackOut)
        {
            blackScreen.SetActive(isBlackOut);
        }
    }

    void MoveProcess()
    {
        Vector2 delta = toMovePosition - (Vector2)flameRect.localPosition;
        float t = 1f - Mathf.Pow(Mathf.Clamp01(1f - (moveSpeed / 10f)), Time.deltaTime * 60f);
        flameRect.localPosition += (Vector3)(delta * t);

        // 移動してるか否か
        if (Mathf.Abs(delta.x / 10f) > 0.1f || Mathf.Abs(delta.y / 10f) > 0.1f)
        {
            isMove = true;
        }
        else
        {
            isMove = false;
        }
    }

    void ScaleProcess()
    {
        Vector2 delta = new Vector2(toScale.x * reverseNum, toScale.y) - (Vector2)flameRect.localScale;
        float t = 1f - Mathf.Pow(Mathf.Clamp01(1f - (scaleSpeed / 10f)), Time.deltaTime * 60f);
        flameRect.localScale += (Vector3)(delta * t);
    }

}
