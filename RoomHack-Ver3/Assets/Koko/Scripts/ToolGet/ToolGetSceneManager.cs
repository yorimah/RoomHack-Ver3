using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
// UnityEditor 名前空間はエディタ専用機能を使う場合に必要
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ToolGetSceneManager : MonoBehaviour
{
    [SerializeField, Header("ツールのデータ入力、外部から入力されたし")]
    ToolGetDataList toolGetDataList;

    [SerializeField, Header("選択肢の数")]
    int selectableToolNum = 3;

    [SerializeField, Header("ToolUIPrefabをアタッチ")]
    ToolUI toolUIPrefab;

    [SerializeField, Header("toolDataBankアタッチ")]
    ToolDataBank toolDataBank;

    [SerializeField, Header("textアタッチ")]
    GeneralUpdateText explainText;

    [SerializeField, Header("ToolUIListDispCanvasあたっち")]
    ToolUIListDisp toolUIListDispCanvas;

    [SerializeField, Header("deckIconアタッチ")]
    ToolUI deckIcon;

    [SerializeField, Header("SceneLoaderをアタッチ")]
    StageSceneLoader stageSceneLoader;

    List<ToolTag> addToolList = new List<ToolTag>();

    List<ToolUI> toolUIList = new List<ToolUI>();

    [SerializeField]
    float sideSpace = 500;

    bool isSelected = false;


    PlayerSaveData data;
    RectTransform deckIconRect;


    // [HideInInspector] 実行時にはこの文字列だけあれば良いのでインスペクタからは隠す
    [HideInInspector]
    [SerializeField] private List<string> sceneToLoad;

    // #if UNITY_EDITOR ～ #endif で囲まれた部分はエディタ上でのみ有効になる
#if UNITY_EDITOR
    // インスペクタに表示するためのSceneAsset型変数
    [Header("遷移先シーン選択")] // インスペクタに見出しを表示
    [SerializeField] private List<SceneAsset> sceneAsset; // ここにシーンファイルをD&Dする
#endif

    private void Start()
    {
        if (deckIcon != null)
        {
            deckIconRect = deckIcon.GetComponent<RectTransform>();
        }

        // セーブデータをロード
        if (SaveManager.Instance != null)
        {
            data = SaveManager.Instance.Load();
        }
        if (data != null && toolUIListDispCanvas != null)
        {
            toolUIListDispCanvas.inputToolList = IntToDeck(data.deckList);
        }

        // ランダムなtoolをリストに入力、重複しない
        List<ToolGetData> dataList = new List<ToolGetData>();
        if (toolGetDataList != null && toolGetDataList.dataList != null)
        {
            dataList.AddRange(toolGetDataList.dataList);
        }

        for (int i = 0; i < selectableToolNum; i++)
        {
            // 全体値を決定
            int totalWeight = 0;
            for (int j = 0; j < dataList.Count; j++)
            {
                totalWeight += Mathf.Max(0, dataList[j].toolWeight);
            }
            if (totalWeight <= 0)
            {
                break;
            }

            // ランダムの値を生成
            int rand = Random.Range(1, totalWeight + 1);

            // ランダムな値に該当するtoolを決定
            int nowWeight = 0;
            for (int j = 0; j < dataList.Count; j++)
            {
                nowWeight += Mathf.Max(0, dataList[j].toolWeight);
                if (nowWeight >= rand)
                {
                    // リストに追加
                    addToolList.Add(dataList[j].toolTag);
                    // 取得済みのツールをリストから削除
                    dataList.RemoveAt(j);
                    break;
                }
            }
        }


        // toolUI生成
        if (toolUIPrefab != null)
        {
            for (int i = 0; i < addToolList.Count; i++)
            {
                ToolUI instanceToolUI = Instantiate(toolUIPrefab, this.transform.position, Quaternion.identity, this.transform);
                toolUIList.Add(instanceToolUI);

                float offset = (-(sideSpace / 2) * (addToolList.Count - 1)) + (sideSpace * i);
                instanceToolUI.GetComponent<RectTransform>().localPosition = new Vector2(offset, -1000);
                instanceToolUI.toMovePosition = new Vector2(offset, 0);

                instanceToolUI.isOpen = true;
                instanceToolUI.thisTool = addToolList[i];
                instanceToolUI.toScale = new Vector2(1.5f, 1.5f);
            }
        }
    }

    private void Update()
    {
        // toolUIListDataCanvasの設定
        if (toolUIListDispCanvas != null && deckIconRect != null)
        {
            toolUIListDispCanvas.startPos = deckIconRect.localPosition;
        }

        // 選択中
        if (!isSelected)
        {
            if (toolUIListDispCanvas != null && toolUIListDispCanvas.isDisp)
            {
                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    toolUIListDispCanvas.isDisp = false;
                }
            }
            else
            {
                // デッキクリックでデッキリスト表示
                if (deckIcon != null && toolUIListDispCanvas != null && deckIcon.isPointerOn && Input.GetKeyDown(KeyCode.Mouse0))
                {
                    toolUIListDispCanvas.isDisp = true;
                }
                else
                {
                    // 取得可能ツールの表示設定
                    for (int i = 0; i < toolUIList.Count; i++)
                    {
                        if (toolUIList[i] == null)
                        {
                            continue;
                        }
                        // マウスがツールの上に載ったら
                        if (toolUIList[i].isPointerOn)
                        {
                            // 拡大して説明文
                            toolUIList[i].toScale = new Vector2(2, 2);
                            if (explainText != null && toolDataBank != null
                                && toolDataBank.TryGetToolData(toolUIList[i].thisTool, out var toolData))
                            {
                                explainText.inputText = toolData.toolText;
                            }

                            // 選択クリック
                            if (Input.GetKeyDown(KeyCode.Mouse0))
                            {
                                isSelected = true;
                                StartCoroutine(ToolSelected(toolUIList[i]));
                                break;
                            }
                        }
                        else
                        {
                            toolUIList[i].toScale = new Vector2(1.5f, 1.5f);
                        }
                    }
                }
            }
        }
        else
        {
            if (toolUIListDispCanvas != null)
            {
                toolUIListDispCanvas.isDisp = false;    // デッキ表示は停止
            }
            if (deckIcon != null)
            {
                deckIcon.toMovePosition = new Vector2(-1500, 0); // アイコンを画面外へ
            }
        }
    }

    // 選択後の演出
    IEnumerator ToolSelected(ToolUI _toolUI)
    {
        // 取得SE
        if (SeManager.Instance != null)
        {
            SeManager.Instance.Play("ToolGet");
        }

        // 取らなかったやつ移動
        for (int i = 0; i < toolUIList.Count; i++)
        {
            if (toolUIList[i] == null) continue;
            float offset = (-(sideSpace / 2) * (addToolList.Count - 1)) + (sideSpace * i);
            toolUIList[i].toMovePosition = new Vector2(offset, 1000);
            toolUIList[i].isOpen = false;
        }
        _toolUI.isOpen = true;
        _toolUI.toMovePosition = Vector2.zero;

        yield return new WaitForSecondsRealtime(1f);

        // 取得ツールUI移動
        _toolUI.toMovePosition = new Vector2(-1500, 0);
        if (explainText != null)
        {
            explainText.inputText = " ";
        }

        yield return new WaitForSecondsRealtime(1f);

        // データ追加
        if (data != null && SaveManager.Instance != null)
        {
            data.deckList.Add((int)_toolUI.thisTool);
            SaveManager.Instance.Save(data);
        }

        // 次のステージを決定してシーンロード
        if (stageSceneLoader != null)
        {
            string nextScene = stageSceneLoader.NextFloorSceneLoad();
            if (!string.IsNullOrEmpty(nextScene))
            {
                SceneManager.LoadScene(nextScene);
            }
            else
            {
                Debug.LogError("ToolGetSceneManager: 遷移先シーン名が空です。");
            }
        }

        // 旧ステージロードスクリプト、コメントアウトしときます
        //if (data.nowFloor < data.stageRange)
        //{
        //    int stageNum = Random.Range(0, sceneToLoad.Count);
        //    // シーン移動
        //    if (sceneToLoad[stageNum] != null)
        //    {
        //        SaveManager.Instance.Save(data);
        //        SceneManager.LoadScene(sceneToLoad[stageNum]);
        //    }
        //    else
        //    {
        //        Debug.LogError("遷移先のシーン名が設定されていません！");
        //    }
        //}
        //else
        //{
        //    SaveManager.Instance.Save(data);
        //    SceneManager.LoadScene("DemoStage1-1");
        //}
    }

    public List<ToolTag> IntToDeck(List<int> _list)
    {
        List<ToolTag> toolDeckList = new List<ToolTag>();
        if (_list == null || toolDataBank == null)
        {
            return toolDeckList;
        }

        for (int i = 0; i < _list.Count; i++)
        {
            if (toolDataBank.TryGetToolDataByInt(_list[i], out var data))
            {
                toolDeckList.Add(data.toolTag);
            }
        }

        return toolDeckList;
    }

    // OnValidateメソッドもエディタ専用
#if UNITY_EDITOR
    // インスペクタで値が変更された時などに自動で呼ばれるメソッド
    private void OnValidate()
    {
        if (sceneToLoad == null)
        {
            sceneToLoad = new List<string>();
        }
        sceneToLoad.Clear();
        if (sceneAsset == null)
        {
            return;
        }
        foreach (var scene in sceneAsset)
        {
            if (scene != null)
            {
                sceneToLoad.Add(scene.name); // 名前だけを保持
            }
        }
    }
#endif

}
