using UnityEngine;
using Zenject;
using System.Collections.Generic;

public class RelicUIManager : MonoBehaviour
{
    [SerializeField, Header("UIPrefabアタッチ")]
    RelicIconUI relicIconPrefab;

    [SerializeField]
    List<RelicIconUI> relicIconUIList = new List<RelicIconUI>();
    List<RectTransform> relicIconRectList = new List<RectTransform>();

    [SerializeField] Vector2 startPos = new Vector2(-900, -450);
    [SerializeField] float space = 100;

    [Inject]
    IGetRelicList relicEvent;

    List<IRelicEvent> relicEventList = new List<IRelicEvent>();

    private void Start()
    {
        if (relicEvent != null)
        {
            relicEventList = relicEvent.relicEvents;
        }
        for (int i = 0; i < relicIconUIList.Count; i++)
        {
            relicIconRectList.Add(relicIconUIList[i] != null ? relicIconUIList[i].GetComponent<RectTransform>() : null);
        }
    }

    public void Update()
    {
        if (relicEventList == null)
        {
            return;
        }

        // 足りなければ生成
        while (relicEventList.Count > relicIconUIList.Count)
        {
            RelicIconUI icon = Instantiate(relicIconPrefab, Vector2.zero, Quaternion.identity, this.transform);
            relicIconUIList.Add(icon);
            relicIconRectList.Add(icon.GetComponent<RectTransform>());
        }

        //Debug.Log(relicEventList.Count);


        for (int i = 0; i < relicIconUIList.Count; i++)
        {
            if (i < relicEventList.Count && relicEventList[i] != null)
            {
                if (!relicIconUIList[i].gameObject.activeSelf)
                {
                    relicIconUIList[i].gameObject.SetActive(true);
                }

                // 表示情報設定
                relicIconUIList[i].thisRelic = relicEventList[i].relicName;
                relicIconUIList[i].isActive = relicEventList[i].IsEventTrigger;

                // 座標指定
                if (i < relicIconRectList.Count && relicIconRectList[i] != null)
                {
                    Vector2 UIPos = startPos;
                    UIPos.y += space * i;
                    relicIconRectList[i].localPosition = UIPos;
                }
            }
            else if (relicIconUIList[i] != null && relicIconUIList[i].gameObject.activeSelf)
            {
                relicIconUIList[i].gameObject.SetActive(false);
            }
        }
    }
}
