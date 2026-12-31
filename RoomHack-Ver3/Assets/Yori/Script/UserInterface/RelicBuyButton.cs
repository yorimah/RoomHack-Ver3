using UnityEngine;
using UnityEngine.UI;
public class RelicBuyButton : WindowSystem
{
    [SerializeField]
    private Text relicNameTextBox;

    [SerializeField]
    private Text relicPriceTextBox;

    [SerializeField]
    private Text relicExplainTextBox;

    [SerializeField]
    private Image iconImage;

    private RelicData relicData;

    [SerializeField]
    private GameObject relicExplainObj;

    ISetMoneyNum setMoneyNum;
    ISetRelicList setRelicList;

    [SerializeField]
    private Vector2 initButtonPos = Vector2.zero;

    GameObject relicWindowObj;

    ISetWindowList addWindowList;
    [SerializeField, Header("生成位置")]
    Vector2 popPostion;
    public void SetRelicButton(RelicData _relicData, ISetMoneyNum _setMoneyNum, ISetRelicList _setRelicList, ISetWindowList _addWindoList)
    {
        addWindowList = _addWindoList;
        relicData = _relicData;
        setMoneyNum = _setMoneyNum;
        setRelicList = _setRelicList;
        if (relicData == null)
        {
            return;
        }
        if (relicNameTextBox != null) relicNameTextBox.text = relicData.nameText;
        if (relicExplainTextBox != null) relicExplainTextBox.text = relicData.explainText;
        if (relicPriceTextBox != null) relicPriceTextBox.text = relicData.relicPrice.ToString();
        if (iconImage != null) iconImage.sprite = relicData.iconImage;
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
    public void InsRelicExplainWindow()
    {
        if (relicData == null || relicExplainObj == null)
        {
            return;
        }
        if (relicWindowObj == null)
        {
            relicWindowObj = Instantiate(relicExplainObj, initButtonPos, Quaternion.identity);
            relicWindowObj.transform.SetParent(transform.root, false);
            relicWindowObj.transform.localPosition = Vector3.zero;
            relicWindowObj.transform.localScale = Vector3.one;
            relicWindowObj.name = relicData.nameText + " : RelicExplainWindow";
            RelicExplainWindow relicExplainWindow = relicWindowObj.GetComponent<RelicExplainWindow>();
            if (relicExplainWindow != null)
            {
                relicExplainWindow.SetRelicButton(relicData, setMoneyNum, setRelicList, addWindowList);
                relicExplainWindow.InitWindow(relicWindowObj.GetComponent<RectTransform>());
                _ = relicExplainWindow.Open();
            }
        }
        else
        {
            var relicExplainWindow = relicWindowObj.GetComponent<RelicExplainWindow>();
            if (relicExplainWindow != null)
            {
                _ = relicExplainWindow.Open();
            }
        }
    }
}
