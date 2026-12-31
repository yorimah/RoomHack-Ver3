using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
public class GameManager : MonoBehaviour
{
    private List<EnemyBase> eList;

    [Inject]
    IGetCleaFlag getFloorData;

    [Inject]
    IGetEnemyList getEnemyList;

    [Inject]
    IStatusSave statusSave;

    [Inject]
    IFloorData floorData;

    [SerializeField]
    StageDataBank stageDataBank;

    void Start()
    {
        eList = getEnemyList.GetEnemies();
    }

    private void Update()
    {
        if (!getFloorData.isClear) ClearCheck();
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!getFloorData.isClear && collision.name == "Player") ClearCheck();
    }

    void ClearCheck()
    {
        if (getFloorData.isClear || eList == null || eList.Count == 0)
        {
            return;
        }
        foreach (var enemy in eList)
        {
            if (enemy != null && !enemy.isDead)
            {
                return;
            }
        }

        getFloorData.SetClear();
        StartCoroutine(ClearSequence());
    }

    IEnumerator ClearSequence()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.playTime = 0;
        }

        yield return new WaitForSecondsRealtime(1.5f);

        floorData.AddNowFloor();
        bool hasStageData = stageDataBank != null
            && stageDataBank.dataList != null
            && floorData.SelectStageNo >= 0
            && floorData.SelectStageNo < stageDataBank.dataList.Count;
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.playTime = 1;
        }
        if (hasStageData && floorData.NowFloor >= stageDataBank.dataList[floorData.SelectStageNo].floorNum)
        {
            statusSave.HitPointInit();
            SaveManager.Instance.Save(statusSave.playerSave());
            SceneManager.LoadScene("ClearDemoScene");
        }
        else
        {
            SaveManager.Instance.Save(statusSave.playerSave());
            SceneManager.LoadScene("ToolGetScene");
        }
    }
}


public interface IGetCleaFlag
{
    public bool isClear { get; }

    public void SetClear();
}

public class ClearManager : IGetCleaFlag
{
    public bool isClear { get; private set; }

    public void SetClear()
    {
        isClear = true;
    }
}
