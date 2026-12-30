using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
public class RamUIDisp : MonoBehaviour
{
    [SerializeField]
    Vector2 defaultPos = new Vector2(0, -200);

    [SerializeField]
    Vector2 space = new Vector2(50, 0);

    public int willUseRam = 0;

    [SerializeField]
    int maxRamCap;
    [SerializeField]
    int nowRamCap;

    //public bool isSkelton = false;

    [SerializeField]
    GameObject ramUIPrefab;

    [SerializeField]
    Sprite ramFill;
    [SerializeField]
    Sprite ramUsed;
    [SerializeField]
    Sprite ramWillUse;

    [SerializeField]
    GeneralUpdateText ramText;

    List<GameObject> ramUIList = new List<GameObject>();
    List<Image> ramImageList = new List<Image>();
    List<RectTransform> ramRectList = new List<RectTransform>();

    [Inject]
    IUseableRam useableRam;

    private void Start()
    {
        maxRamCap = (int)useableRam.RamCapacity;
        // rmaxRamCapの値だけUI生成
        for (int i = 0; i < maxRamCap; i++)
        {
            GameObject ramObj = Instantiate(ramUIPrefab, this.transform.position, Quaternion.identity, this.gameObject.transform);
            RectTransform ramRect = ramObj.GetComponent<RectTransform>();
            Image ramImage = ramObj.GetComponent<Image>();

            ramUIList.Add(ramObj);
            ramRectList.Add(ramRect);
            ramImageList.Add(ramImage);

            if (ramRect != null)
            {
                Vector3 rot = ramRect.localEulerAngles;
                rot.z = 90;
                ramRect.localEulerAngles = rot;
            }
        }

    }

    private void Update()
    {

        nowRamCap = (int)useableRam.RamNow;

        for (int i = 0; i < maxRamCap && i < ramImageList.Count; i++)
        {
            if (ramImageList[i] == null) continue;
            if (nowRamCap > i)
            {
                if (nowRamCap - willUseRam <= i)
                {
                    ramImageList[i].sprite = ramWillUse;
                }
                else
                {
                    ramImageList[i].sprite = ramFill;
                }
            }
            else
            {
                ramImageList[i].sprite = ramUsed;
            }
        }

        for (int i = 0; i < ramUIList.Count; i++)
        {
            if (i < ramImageList.Count && ramImageList[i] != null)
            {
                ramImageList[i].color = Color.white;
            }

            // 位置設定
            if (i < ramRectList.Count && ramRectList[i] != null)
            {
                Vector2 ramPos = defaultPos + new Vector2((maxRamCap - 1) * -space.x / 2 + i * space.x, (maxRamCap - 1) * -space.y / 2 + i * space.y);
                ramRectList[i].anchoredPosition = ramPos;
            }
        }

        //現在のramの値が変わると
        if (useableRam.RamNow != nowRamCap)
        {
            nowRamCap = (int)useableRam.RamNow;

            // 表示切替
            for (int i = 0; i < maxRamCap; i++)
            {
                if (i < nowRamCap)
                {
                    ramUIList[i].transform.GetChild(0).gameObject.SetActive(true);
                }
                else
                {
                    ramUIList[i].transform.GetChild(0).gameObject.SetActive(false);
                }
            }
        }

        //ramText.inputText = nowRamCap.ToString("00");
    }
}
