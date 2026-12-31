using UnityEngine;
using Zenject;

public class StageSceneLoader : MonoBehaviour
{
    [SerializeField, Header("要アタッチ")]
    StageDataBank stageDataBank;

    StageData nowStageData;
    RandomFloorData nowRandomFloorData;

    string loadScene;

    [SerializeField]
    int nowStageNum = 0;
    [SerializeField]
    int nowFloor = 0;
    [Inject]
    IFloorData floorData;

    public string NextFloorSceneLoad()
    {
        loadScene = string.Empty;

        if (floorData == null || stageDataBank == null || stageDataBank.dataList == null)
        {
            Debug.LogError("StageSceneLoader: 必要な参照が未設定です。");
            return loadScene;
        }

        nowStageNum = floorData.SelectStageNo;
        nowFloor = floorData.NowFloor;

        if (nowStageNum < 0 || nowStageNum >= stageDataBank.dataList.Count)
        {
            Debug.LogError($"StageSceneLoader: SelectStageNo({nowStageNum}) が範囲外です。");
            return loadScene;
        }

        // 現在のステージを取得
        nowStageData = stageDataBank.dataList[nowStageNum];
        nowRandomFloorData = null;

        if (nowStageData == null || nowStageData.dataList == null)
        {
            Debug.LogError($"StageSceneLoader: ステージ {nowStageNum} のデータが未設定です。");
            return loadScene;
        }

        // 現在のフロアナンバーから次のランダムフロアデータを取得
        for (int i = 0; i < nowStageData.dataList.Count; i++)
        {
            if (nowStageData.dataList[i] == null)
            {
                continue;
            }
            if (nowStageData.dataList[i].floorNo > nowFloor)
            {
                break;
            }
            nowRandomFloorData = nowStageData.dataList[i].randomFloorData;
        }

        if (nowRandomFloorData == null || nowRandomFloorData.dataList == null || nowRandomFloorData.dataList.Count == 0)
        {
            Debug.LogError($"StageSceneLoader: フロア {nowFloor} に対応するデータが見つかりません。");
            return loadScene;
        }

        // 次のフロアをランダムで取得
        int totalWaight = 0;
        for (int i = 0; i < nowRandomFloorData.dataList.Count; i++)
        {
            totalWaight += Mathf.Max(0, nowRandomFloorData.dataList[i].weight);
        }

        if (totalWaight <= 0)
        {
            loadScene = nowRandomFloorData.dataList[0].floorScene;
            return loadScene;
        }

        int rand = Random.Range(0, totalWaight);

        int nowWaight = 0;
        for (int i = 0; i < nowRandomFloorData.dataList.Count; i++)
        {
            nowWaight += Mathf.Max(0, nowRandomFloorData.dataList[i].weight);
            if (nowWaight > rand)
            {
                loadScene = nowRandomFloorData.dataList[i].floorScene;
                break;
            }
        }

        return loadScene;
    }
}
