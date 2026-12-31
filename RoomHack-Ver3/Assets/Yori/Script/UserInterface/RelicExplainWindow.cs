using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// レリックの詳細を表示するウィンドウを制御するスクリプト
/// </summary>
public class RelicExplainWindow : WindowSystem
{
    [SerializeField]
    private Image iconImage;

    private RelicData relicData;

    ISetMoneyNum setMoneyNum;
    ISetRelicList setRelicList;

    [SerializeField]
    private WindowMove windowMove;

    private ISetWindowList setWindowList;

    [SerializeField]
    GeneralUpdateText relicNameUpdate;
    [SerializeField]    
    GeneralUpdateText relicExpUpdate;
    [SerializeField]
    GeneralUpdateText relicPriceUpdate;

    List<GeneralUpdateText> generalUpdateTexts = new();
    private bool textStarted = false;

    public void SetRelicButton(RelicData _relicData, ISetMoneyNum _setMoneyNum, ISetRelicList _setRelicList, ISetWindowList _setWindowList)
    {
        relicData = _relicData;
        setMoneyNum = _setMoneyNum;
        setRelicList = _setRelicList;
        if (iconImage != null && relicData != null)
        {
            iconImage.sprite = relicData.iconImage;
        }
        setWindowList = _setWindowList;
        if (setWindowList != null && windowMove != null)
        {
            setWindowList.AddWindowList(windowMove);
        }
    }

    void Start()
    {
        if (relicNameUpdate != null) generalUpdateTexts.Add(relicNameUpdate);
        if (relicExpUpdate != null) generalUpdateTexts.Add(relicExpUpdate);
        if (relicPriceUpdate != null) generalUpdateTexts.Add(relicPriceUpdate);
        foreach (var generalUpdateText in generalUpdateTexts)
        {
            generalUpdateText.delay = 3;
        }
        TextUpdateInit();
        windowRect = this.GetComponent<RectTransform>();
        if (!textStarted)
        {
            RunningText();
        }
    }

    public void PushBuy()
    {
        if (setMoneyNum != null && setRelicList != null && relicData != null)
        {
            if (setMoneyNum.CanUseMoney(relicData.relicPrice))
            {
                setMoneyNum.UseMoney(relicData.relicPrice);
                setRelicList.AddRelic(relicData.relicName);
            }
        }
    }

    protected override void OnClosed()
    {
        base.OnClosed();
        if (setWindowList != null && windowMove != null)
        {
            setWindowList.RemoveWindowList(windowMove);
        }
        Destroy(gameObject);
    }

    protected override void OnOpened()
    {
        base.OnOpened();
        if (!textStarted)
        {
            RunningText();
        }
    }
    public void TextUpdateInit()
    {
        foreach (var generalUpdateText in generalUpdateTexts)
        {
            generalUpdateText.inputText = " ";
            generalUpdateText.isRunning = false;
        }
    }

    public void RunningText()
    {
        if (relicData == null)
        {
            return;
        }
        textStarted = true;
        if (relicNameUpdate != null) relicNameUpdate.inputText = relicData.nameText;
        if (relicExpUpdate != null) relicExpUpdate.inputText = relicData.explainText;
        if (relicPriceUpdate != null) relicPriceUpdate.inputText = "$ : " + relicData.relicPrice.ToString();
        foreach (var generalUpdateText in generalUpdateTexts)
        {
            generalUpdateText.isRunning = true;
        }
    }
}
