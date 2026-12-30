using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.EventSystems;
public class RelicButtonController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField, Header("要アタッチ")]
    RelicDataBank relicDataBank;

    [SerializeField, Header("生成するボタン")]
    private RelicBuyButton insButtonObj;

    private RelicBuyButton insObj;

    private int buttonSpace = -200;

    private Vector3 initButtonPos = new Vector3(0, 150, 0);

    private List<RectTransform> insObjList = new List<RectTransform>();

    private RectTransform backGroundRect;

    [Inject]
    ISetMoneyNum setMoneyNum;

    [Inject]
    ISetRelicList setRelicList;

    [Inject]
    ISetWindowList addWindoList;
    public void Start()
    {
        OnMouse = false;
        backGroundRect = this.gameObject.GetComponent<RectTransform>();
        for (int i = 1; i < relicDataBank.relicDataList.Count; i++)
        {
            insObj = Instantiate(insButtonObj, initButtonPos, Quaternion.identity);
            insObj.transform.SetParent(this.transform, false);
            insObj.transform.localPosition = new Vector3(0, 500 + buttonSpace * i, 0);
            insObj.transform.localScale = Vector3.one;
            insObjList.Add(insObj.GetComponent<RectTransform>());
            insObj.SetRelicButton(relicDataBank.relicDataList[i], setMoneyNum, setRelicList, addWindoList);
            insObj.gameObject.name = relicDataBank.relicDataList[i].nameText + "Button";
        }
    }
    bool OnMouse;
    public void Update()
    {
        if (OnMouse && insObjList.Count > 0 && backGroundRect != null)
        {
            var scroll = Mathf.Clamp(Input.mouseScrollDelta.y, -2f, 2f);
            if (Mathf.Approximately(scroll, 0f))
            {
                return;
            }
            float deltaY = -scroll * 10f;
            if (insObjList[insObjList.Count - 1].anchoredPosition.y + deltaY <= backGroundRect.rect.height / 2f
                && insObjList[0].anchoredPosition.y + deltaY >= -backGroundRect.rect.height / 2f)
            {
                foreach (var objRect in insObjList)
                {
                    if (objRect != null)
                    {
                        objRect.anchoredPosition += new Vector2(0f, deltaY);
                    }
                }
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        OnMouse = true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        OnMouse = false;
    }
}
